using System;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Xml;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ServiceModel.Syndication;

/// <summary>
/// Descripción breve de InfoAcreditado
/// </summary>
public class InfoGeneral
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    private string cdgEmpresa;

    public InfoGeneral()
    {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //OBTIENE LA INFORMACION DE LOS CHEQUES DE LOS ACREDITADOS
    public string getAcredCheque(int tipo, string coord, string cuenta, string fecha, string cdgclns, string ciclo, string clns)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryFecha = string.Empty;
        string queryFechaAcred = string.Empty;
        string queryCdgclns = string.Empty;
        string queryCdgclnsAcred = string.Empty;
        string xml = "";

        //tipo = 1 Consulta para obtener la lista de cheques de desembolso
        //tipo = 2 Consulta para obtener la lista de cheques de devolucion de garantias  
        if (tipo == 1)
        {
            if (fecha != "")
            {
                queryFecha = "AND PRN.INICIO = '" + fecha + "' ";
                queryFechaAcred = "AND PRC.INICIO = '" + fecha + "' ";
            }
            if (cdgclns != "" && ciclo != "")
            {
                queryCdgclns = "AND PRN.CDGNS = '" + cdgclns + "' " +
                               "AND PRN.CICLO = '" + ciclo + "' ";

                queryCdgclnsAcred = "AND PRC.CDGCLNS = '" + cdgclns + "' " +
                                    "AND PRC.CICLO = '" + ciclo + "' ";
            }

            query = "SELECT PRC.CDGNS, " +
                    "PRC.CICLO, " +
                    "PRC.CDGCL, " +
                    "PRC.CANTAUTOR CANTIDAD, " +
                    "PRC.NOCHEQUE, " +
                    "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBREC, " +
                    "NS.NOMBRE GRUPO, " +
                    "(SELECT CODIGO " +
                     "FROM CHEQUERA " +
                     "WHERE CDGEM = PRC.CDGEM " +
                     "AND TO_NUMBER(CHEQUEINICIAL) <= TO_NUMBER(PRC.NOCHEQUE) " +
                     "AND TO_NUMBER(CHEQUEFINAL) >= TO_NUMBER(PRC.NOCHEQUE) " +
                     "AND CDGCO = '" + coord + "' " +
                     "AND CDGCB = '" + cuenta + "' " +
                    "AND ESTATUS = 'A') CHEQUERA " +
                    "FROM PRN, PRC, NS, CL " +
                    "WHERE PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGCO = '" + coord + "' " +
                    "AND PRN.SITUACION = 'T' " +
                    queryFecha +
                    queryCdgclns +
                    "AND PRC.CDGEM = PRN.CDGEM " +
                    "AND PRC.CDGNS = PRN.CDGNS " +
                    "AND PRC.CICLO = PRN.CICLO " +
                    "AND PRC.CLNS = '" + clns + "' " +
                    "AND PRC.CDGCB = '" + cuenta + "' " +
                    "AND PRC.NOCHEQUE IS NOT NULL " +
                    "AND NS.CDGEM = PRN.CDGEM " +
                    "AND NS.CODIGO = PRN.CDGNS " +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "UNION " +
                    "SELECT PRC.CDGNS, " +
                    "PRC.CICLO, " +
                    "PRC.CDGCL, " +
                    "PRC.CANTAUTOR CANTIDAD, " +
                    "PRC.NOCHEQUE, " +
                    "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBREC, " +
                    "NULL GRUPO, " +
                    "(SELECT CODIGO " +
                     "FROM CHEQUERA " +
                     "WHERE CDGEM = PRC.CDGEM " +
                     "AND TO_NUMBER(CHEQUEINICIAL) <= TO_NUMBER(PRC.NOCHEQUE) " +
                     "AND TO_NUMBER(CHEQUEFINAL) >= TO_NUMBER(PRC.NOCHEQUE) " +
                     "AND CDGCO = '" + coord + "' " +
                     "AND CDGCB = '" + cuenta + "' " +
                    "AND ESTATUS = 'A') CHEQUERA " +
                    "FROM PRC, CL " +
                    "WHERE PRC.CDGEM = '" + empresa + "' " +
                    "AND PRC.CDGCO = '" + coord + "' " +
                    "AND PRC.SITUACION = 'T' " +
                    queryFechaAcred +
                    queryCdgclnsAcred +
                    "AND PRC.CLNS = '" + clns + "' " +
                    "AND PRC.CDGCB = '" + cuenta + "' " +
                    "AND PRC.NOCHEQUE IS NOT NULL " +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "ORDER BY NOCHEQUE";
        }
        else if (tipo == 2)
        {
            if (fecha != "")
                queryFecha = "AND PGS.FPAGO = '" + fecha + "' ";
            if (cdgclns != "")
                queryCdgclns = "AND PGS.CDGCLNS = '" + cdgclns + "' ";

            query = "SELECT CASE WHEN PGS.CLNS = 'G' THEN " +
                        "PGS.CDGCLNS " +
                    "ELSE " +
                        "NULL " +
                    "END CDGNS, " +
                    "PGS.CICLO, " +
                    "PGS.CDGCL, " +
                    "ABS(PGS.CANTIDAD) CANTIDAD, " +
                    "PGS.NOCHEQUE, " +
                    "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBREC, " +
                    "CASE WHEN PGS.CLNS = 'G' THEN " +
                        "NOMBREC(PGS.CDGEM,PGS.CDGCLNS,PGS.CLNS,'N',NULL,NULL,NULL,NULL) " +
                    "ELSE " +
                        "NULL " +
                    "END GRUPO, " +
                    "(SELECT CODIGO " +
                    "FROM CHEQUERA " +
                    "WHERE CDGEM = PGS.CDGEM " +
                    "AND TO_NUMBER(CHEQUEINICIAL) <= TO_NUMBER(PGS.NOCHEQUE) " +
                    "AND TO_NUMBER(CHEQUEFINAL) >= TO_NUMBER(PGS.NOCHEQUE) " +
                    "AND CDGCO = '" + coord + "' " +
                    "AND CDGCB = '" + cuenta + "' " +
                    "AND ESTATUS = 'A') CHEQUERA " +
                    "FROM PAG_GAR_SIM PGS, CL " +
                    "WHERE PGS.CDGEM = '" + empresa + "' " +
                    queryCdgclns +
                    "AND PGS.CLNS = '" + clns + "' " +
                    queryFecha +
                    "AND PGS.CDGCB = '" + cuenta + "' " +
                    "AND PGS.ESTATUS <> 'CA' " +
                    "AND PGS.NOCHEQUE IS NOT NULL " +
                    "AND CL.CDGEM = PGS.CDGEM " +
                    "AND CL.CODIGO = PGS.CDGCL " +
                    "ORDER BY PGS.NOCHEQUE";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getActivaContSolic(string tipoProd, string prodCred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM PCR " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGTPC = '" + tipoProd + "' " +
                       "AND CODIGO = '" + prodCred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL CREDITO Y SUS MOVIMIENTOS DE DEVOLUCION DE EXCEDENTE
    public string getDevExcedente(string cdgclns, string ciclo, string clns, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NS.NOMBRE, " +
                       "PDE.CICLO, " +
                       "NS.CDGCO, " +
                       "PDE.SECMOV, " +
                       "PDE.CANTIDAD MONTO, " +
                       "PDE.ESTATUS, " +
                       "1 CONSMESA," +
                       "TO_CHAR(PDE.FPAGO, 'DD/MM/YYYY') FECHA, " +
                       "CME.NOMBRE DESCRIPCION, " +
                       "PR.CDGCLNSREL, " +
                       "PR.CLNSREL, " +
                       "PR.CICLOREL " +
                       "FROM PAG_DEV_EXC PDE, CAT_DEV_EXCEDENTE CME, NS, PRN_RELAC PR " +
                       "WHERE PDE.CDGEM = '" + empresa + "' " +
                       "AND PDE.CDGCLNS = '" + cdgclns + "' " +
                       "AND PDE.CICLO = '" + ciclo + "' " +
                       "AND PDE.CLNS = '" + clns + "' " +
                       "AND PDE.ESTATUS IN ('RE') " +
                       "AND PDE.NOCHEQUE IS NULL " +
                       "AND PDE.FEXPCHEQUE >= TRUNC(SYSDATE) " +
                       "AND FNSDOEXCEDENTE(PDE.CDGEM,PDE.CDGCLNS,PDE.CICLO,PDE.CLNS) >= 0 " +
                       "AND PR.CDGEM(+) = PDE.CDGEM " +
                       "AND PR.CDGCLNS(+) = PDE.CDGCLNS " +
                       "AND PR.CICLO(+) = PDE.CICLO " +
                       "AND PR.CLNS(+) = PDE.CLNS " +
                       "AND NS.CDGEM = PDE.CDGEM " +
                       "AND NS.CODIGO = PDE.CDGCLNS " +
                       "AND NS.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "AND CME.CODIGO = PDE.ESTATUS " +
                       "UNION " +
                       "SELECT NOMBREC(CL.CDGEM,CL.CODIGO,'I','N',NULL,NULL,NULL,NULL) NOMBRE, " +
                       "PDE.CICLO, " +
                       "CL.CDGCO, " +
                       "PDE.SECMOV, " +
                       "PDE.CANTIDAD MONTO, " +
                       "PDE.ESTATUS, " +
                       "0 CONSMESA, " +
                       "TO_CHAR(PDE.FPAGO, 'DD/MM/YYYY') FECHA, " +
                       "CME.NOMBRE DESCRIPCION, " +
                       "PR.CDGCLNSREL, " +
                       "PR.CLNSREL, " +
                       "PR.CICLOREL " +
                       "FROM PAG_DEV_EXC PDE, CAT_DEV_EXCEDENTE CME, CL, PRN_RELAC PR " +
                       "WHERE PDE.CDGEM = '" + empresa + "' " +
                       "AND PDE.CDGCLNS = '" + cdgclns + "' " +
                       "AND PDE.CICLO = '" + ciclo + "' " +
                       "AND PDE.CLNS = '" + clns + "' " +
                       "AND PDE.ESTATUS IN ('RE') " +
                       "AND PDE.NOCHEQUE IS NULL " +
                       "AND PDE.FEXPCHEQUE >= TRUNC(SYSDATE) " +
                       "AND FNSDOEXCEDENTE(PDE.CDGEM,PDE.CDGCLNS,PDE.CICLO,PDE.CLNS) >= 0 " +
                       "AND PR.CDGEM(+) = PDE.CDGEM " +
                       "AND PR.CDGCLNS(+) = PDE.CDGCLNS " +
                       "AND PR.CICLO(+) = PDE.CICLO " +
                       "AND PR.CLNS(+) = PDE.CLNS " +
                       "AND CL.CDGEM = PDE.CDGEM " +
                       "AND CL.CODIGO = PDE.CDGCLNS " +
                       "AND CL.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "AND CME.CODIGO = PDE.ESTATUS";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO DEL NUEVO CICLO QUE GENERA LA SOLICITUD
    public string getHorarioReunion(string cdgclns, string clns, string ciclo)
    {
        DataSet dref = new DataSet();
        string query = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (clns == "G")
        {
            query = "SELECT HORARIO " +
                    ",NOACUERDO " +
                    "FROM PRN " +
                    "WHERE CDGEM = '" + empresa + "' " +
                    "AND CDGNS = '" + cdgclns + "' " +
                    "AND CICLO = '" + ciclo + "'";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRESTAMO LIQUIDADO CON SALDO A FAVOR
    public string getInfoCredExc(string cdgclns, string ciclo, string clns)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NOMBREC(CD.CDGEM,CD.CDGCLNS,CD.CLNS,'N',NULL,NULL,NULL,NULL) NOMBRE " +
                       ",FNSDOEXCEDENTE(CD.CDGEM,CD.CDGCLNS,CD.CICLO,CD.CLNS) SALDOEXC " +
                       "FROM TBL_CIERRE_DIA CD " +
                       "WHERE CD.CDGEM = '" + empresa + "' " +
                       "AND CD.CDGCLNS = '" + cdgclns + "' " +
                       "AND CD.CLNS = '" + clns + "' " +
                       "AND CD.CICLO = '" + ciclo + "' " +
                       "AND CD.FECHA_LIQUIDA IS NOT NULL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRESTAMO DEL ACREDITADO (GRUPAL O INDIVIDUAL)
    public string getInfoPrnAcred(string acred, string ciclo, string clns)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRC.*, " +
                       "TO_CHAR(PRC.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(PRC.INICIO, 'DD/MM/YYYY') FECINICIO " +
                       "FROM PRC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND CLNS = '" + clns + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO DEL NUEVO CICLO QUE GENERA LA SOLICITUD
    public string getNvoCicloSolic(string cdgclns, string clns)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string ciclo = string.Empty;

        int iRes = oE.myExecuteNonQuery(ref ciclo, "SPGENERANUEVOCICLO", CommandType.StoredProcedure,
               oP.ParamsNvoCiclo(empresa, cdgclns, clns));

        return ciclo;
    }

    //OBTIENE LA INFORMACION DE REGISTROS DE CHEQUES DE DESEMBOLSO O GARANTIAS 
    public string getReimpCheques(string tipo, string cdgclns, string clns, string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        //TIPO = D Consulta de cheques de desembolso
        //TIPO = G Consulta de movimientos de garantia del grupo
        //TIPO = E Consulta de movimientos de devolución de excedente 
        if (tipo == "D")
        {
            query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I','A','','','','') NOMBREC, " +
                    "PRC.CDGNS, " +
                    "PRC.CDGCL, " +
                    "PRC.CICLO, " +
                    "PRC.CANTENTRE, " +
                    "PRC.CANTAUTOR, " +
                    "PRC.CDGCB, " +
                    "PRC.FEXP, " +
                    "PRC.NOCHEQUE " +
                    "FROM PRC, PRN, CL " +
                    "WHERE PRC.CDGEM = '" + empresa + "' " +
                    "AND PRC.CDGNS =   '" + cdgclns + "' " +
                    "AND PRC.SITUACION IN ('T','E') " +
                    "AND PRC.FEXP >= TRUNC(SYSDATE - 1) " +
                    "AND PRC.NOCHEQUE IS NOT NULL " +
                    "AND PRN.CDGEM = PRC.CDGEM " +
                    "AND PRN.CDGNS = PRC.CDGNS " +
                    "AND PRN.CICLO = PRC.CICLO " +
                    "AND PRN.CDGCB = PRC.CDGCB " +
                    "AND PRN.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "ORDER BY PRC.CDGCL";
        }
        else if (tipo == "G")
        {
            query = "SELECT PGS.NOMBRE NOMBREC, " +
                    "PGS.CDGCLNS CDGNS, " +
                    "PGS.CDGCL, " +
                    "PGS.CICLO, " +
                    "PGS.CANTIDAD, " +
                    "PGS.CDGCB, " +
                    "PGS.FPAGO, " +
                    "PGS.NOCHEQUE, " +
                    "CMG.DESCRIPCION " +
                    "FROM PAG_GAR_SIM PGS, CAT_MOVS_GAR CMG, NS " +
                    "WHERE PGS.CDGEM = '" + empresa + "' " +
                    "AND PGS.CDGCLNS = '" + cdgclns + "' " +
                    "AND PGS.CLNS = '" + clns + "' " +
                    "AND PGS.ESTATUS <> 'CA' " +
                    "AND TRUNC(PGS.FEXP) >= TRUNC(SYSDATE - 1) " +
                    "AND PGS.NOCHEQUE IS NOT NULL " +
                    "AND CMG.CODIGO = PGS.ESTATUS " +
                    "AND NS.CDGEM = PGS.CDGEM " +
                    "AND NS.CODIGO = PGS.CDGCLNS " +
                    "AND NS.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                    "ORDER BY PGS.FPAGO, PGS.NOCHEQUE";
        }
        else if (tipo == "E")
        {
            query = "SELECT PDE.NOMBRE NOMBREC, " +
                    "PDE.CDGCLNS CDGNS, " +
                    "PDE.CDGCL, " +
                    "PDE.CICLO, " +
                    "PDE.CANTIDAD, " +
                    "PDE.CDGCB, " +
                    "PDE.FPAGO, " +
                    "PDE.NOCHEQUE, " +
                    "CDE.NOMBRE DESCRIPCION " +
                    "FROM PAG_DEV_EXC PDE, CAT_DEV_EXCEDENTE CDE, NS " +
                    "WHERE PDE.CDGEM = '" + empresa + "' " +
                    "AND PDE.CDGCLNS = '" + cdgclns + "' " +
                    "AND PDE.CLNS = '" + clns + "' " +
                    "AND PDE.ESTATUS IN ('RE') " +
                    "AND TRUNC(PDE.FEXP) >= TRUNC(SYSDATE - 1) " +
                    "AND PDE.NOCHEQUE IS NOT NULL " +
                    "AND CDE.CODIGO = PDE.ESTATUS " +
                    "AND NS.CDGEM = PDE.CDGEM " +
                    "AND NS.CODIGO = PDE.CDGCLNS " +
                    "AND NS.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                    "UNION " +
                    "SELECT PDE.NOMBRE AS NOMBREC, " +
                    "PDE.CDGCLNS CDGNS, " +
                    "PDE.CDGCL, " +
                    "PDE.CICLO, " +
                    "PDE.CANTIDAD, " +
                    "PDE.CDGCB, " +
                    "PDE.FPAGO, " +
                    "PDE.NOCHEQUE, " +
                    "CDE.NOMBRE DESCRIPCION " +
                    "FROM PAG_DEV_EXC PDE, CAT_DEV_EXCEDENTE CDE, CL " +
                    "WHERE PDE.CDGEM = '" + empresa + "' " +
                    "AND PDE.CDGCLNS = '" + cdgclns + "' " +
                    "AND PDE.CLNS = '" + clns + "' " +
                    "AND PDE.ESTATUS IN ('RE') " +
                    "AND TRUNC(PDE.FEXP) >= TRUNC(SYSDATE - 1) " +
                    "AND PDE.NOCHEQUE IS NOT NULL " +
                    "AND CDE.CODIGO = PDE.ESTATUS " +
                    "AND CL.CDGEM = PDE.CDGEM " +
                    "AND CL.CODIGO = PDE.CDGCLNS " +
                    "AND CL.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                    "ORDER BY FPAGO, NOCHEQUE";
        }
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE INFORMACION DEL RESULTADO DE LA EVALUACION DEL AREA DE CREDITO
    public string getResEvaluacion(string codigo, string ciclo, string tipoCred)
    {
        DataSet dref = new DataSet();
        string query = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (tipoCred == "G")
        {
            query = "SELECT NS.NOMBRE " +
                    ",CO.NOMBRE CONVENIO " +
                    ",SN.INICIO " +
                    ",ROUND(SN.CANTAUTOR,2) CANTAUTOR " +
                    "FROM SN, CO, NS " +
                    "WHERE SN.CDGEM = '" + empresa + "' " +
                    "AND SN.CDGNS = '" + codigo + "' " +
                    "AND (SN.CICLO = '" + ciclo + "' OR SN.CICLOR = '" + ciclo + "') " +
                    "AND CO.CDGEM = SN.CDGEM " +
                    "AND CO.CODIGO = SN.CDGCO " +
                    "AND NS.CDGEM = SN.CDGEM " +
                    "AND NS.CODIGO = SN.CDGNS";
        }
        else if (tipoCred == "I")
        {
            query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMBRE " +
                    ",CO.NOMBRE CONVENIO " +
                    ",SC.INICIO " +
                    ",ROUND(SC.CANTAUTOR,2) CANTAUTOR " +
                    "FROM SC, CO, CL " +
                    "WHERE SC.CDGEM = '" + empresa + "' " +
                    "AND SC.CDGCLNS = '" + codigo + "' " +
                    "AND SC.CLNS = '" + tipoCred + "' " +
                    "AND (SC.CICLO = '" + ciclo + "' OR SC.CICLOR = '" + ciclo + "') " +
                    "AND CO.CDGEM = SC.CDGEM " +
                    "AND CO.CODIGO = SC.CDGCO " +
                    "AND CL.CDGEM = SC.CDGEM " +
                    "AND CL.CODIGO = SC.CDGCL";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METoDO QUE CONSULTA EL SALDO DE CAPITAL E INTERES EN DETERMINADO CICLO
    public string getSaldoCapInt(string codigo, string clns, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SALDOCAPITALPRC(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CANTENTRE, PRC.TASA, PRC.PLAZO, PRC.PERIODICIDAD, PRC.CDGMCI, PRC.INICIO, PRC.DIAJUNTA, PRC.MULTPER, PRC.PERIGRCAP, PRC.PERIGRINT, PRC.DESFASEPAGO, PRC.CDGTI, PRC.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N') CAPITAL " +
                       ",SALDOINTERESPRC(PRC.CDGEM, PRC.CDGCL, PRC.CICLO, PRC.CLNS, PRC.CDGCLNS, PRC.CANTENTRE, PRC.TASA, PRC.PLAZO, PRC.PERIODICIDAD, PRC.CDGMCI, PRC.INICIO, PRC.DIAJUNTA, PRC.MULTPER, PRC.PERIGRCAP, PRC.PERIGRINT, PRC.DESFASEPAGO, PRC.CDGTI, PRC.MODOAPLIRECA, TRUNC(SYSDATE)) INTERES " +
                       "FROM PRC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCLNS = '" + codigo + "' " +
                       "AND CLNS = '" + clns + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA EL SALDO DE COMISION Y SEGURO
    public string getSaldoComSeg(string cdgclns, string clns, string ciclo)
    {
        string query = string.Empty;
        string xml = string.Empty;
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        query = "SELECT CDGCLNS " +
                ",CLNS " + 
                ",CICLO" +
                ",FNSDOCOMISION(CDGEM,CDGCLNS,CLNS,CICLO) COMISION " +
                ",FNSDOSEGURO(CDGEM,CDGCLNS,CLNS,CICLO) SEGURO " +
                "FROM PRC " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGCLNS = '" + cdgclns + "' " +
                "AND CLNS = '" + clns + "' " +
                "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE SIMULA EL MONTO A PAGAR EN UNA FECHA DETERMINADA
    public string getSimulacion(string codigo, string ciclo, string tipoCred, string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string query = string.Empty;
        string empresa = cdgEmpresa;

        if (tipoCred == "G")
        {
            query = "SELECT FNCALTOTALPAGAR(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, 'G', '" + fecha + "') TOTAL_A_PAGAR " +
                   "FROM PRN " +
                   "WHERE CDGEM = '" + empresa + "' " +
                   "AND CDGNS = '" + codigo + "' " +
                   "AND CICLO = '" + ciclo + "' " +
                   "AND SITUACION = 'E'";
        }
        else if (tipoCred == "I")
        {
            query = "SELECT FNCALTOTALPAGAR(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, '" + fecha + "') TOTAL_A_PAGAR " +
                   "FROM PRC " +
                   "WHERE CDGEM = '" + empresa + "' " +
                   "AND CDGCLNS = '" + codigo + "' " +
                   "AND CICLO = '" + ciclo + "' " +
                   "AND CLNS = '" + tipoCred + "' " +
                   "AND SITUACION = 'E'";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA SITUACION DE LAS SOLICITUDES DEL GRUPO
    public string getSituacionSolic(string cdgclns)
    {
        string sql = string.Empty;
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        int iRes = 0;
        string status = string.Empty;
        try
        {
            iRes = oE.myExecuteNonQuery(ref status, "ESIACOM.SPSITUACIONSOLIC", CommandType.StoredProcedure,
            oP.ParamsSituacionSolic(empresa, cdgclns/*, "G"*/));
            return status;
        }
        catch (Exception ex)
        {
            string mensaje = ex.Message;
            return mensaje;
        }
    }
}
