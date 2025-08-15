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
public class InfoGrupo
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    private string cdgEmpresa;

    public InfoGrupo()
    {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //EXTRAE LA BITACORA DE PAGOS DEL GRUPO SEGUN EL CRITERIO DE BUSQUEDA
    public string getEdoCuenta(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TO_CHAR(FREALDEP,'DD/MM/YYYY') FECHA " +
                       ",CANTIDAD " +
                       ",DECODE(TIPO,'PD','Pago','AA','Ajuste Abono','CI','Condonación Interes','AC','Ajuste Cargo','MI','Intereses Extraordinarios') DESCRIPCION " +
                       "FROM MP " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCLNS = '" + grupo + "' " +
                       "AND CLNS = 'G' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND TIPO IN ('PD','AA','CI','AC','MI') " +
                       "AND ESTATUS <> 'E' " +
                       "AND CDGCLNS || CLNS || CICLO || PERIODO || TIPO || FREALDEP NOT IN (SELECT CDGCLNS || CLNS || CICLO || PERIODO || TIPO || FREALDEP  " +
                                                                                           "FROM MP " +
                                                                                           "WHERE CDGEM = '" + empresa + "' " +
                                                                                           "AND CDGCB IS NULL " +
                                                                                           "AND CDGCLNS || CICLO || CLNS || FREALDEP IN (SELECT CDGCLNS || CICLO || CLNS || FREALDEP " +
                                                                                                                                        "FROM MP " +
                                                                                                                                        "WHERE CDGEM = '" + empresa + "' " +
                                                                                                                                        "AND TIPO IN ('AC', 'MI') " +
                                                                                                                                        "AND CDGCLNS || CLNS || FREALDEP IN (SELECT CDGCLNS || CLNS || FPAGO " +
                                                                                                                                                                            "FROM PAG_GAR_SIM " +
                                                                                                                                                                            "WHERE CDGEM = '" + empresa + "' " +
                                                                                                                                                                            "AND CDGCB = '19' " +
                                                                                                                                                                            "AND ESTATUS = 'RE') " +
                                                                                                                                        "GROUP BY CDGCLNS, CICLO, CLNS, FREALDEP)) " +
                       "ORDER BY FREALDEP, PERIODO, SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL GRUPO Y SU SALDO DE GARANTIA
    public string getGLGrupo(string grupo, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NS.NOMBRE, " +
                       "FNSDOGARANTIA(NS.CDGEM, NS.CODIGO, '01', 'G') SALDOGL, " +
                       "(SELECT MAX(CICLO) FROM SN WHERE CDGEM = NS.CDGEM AND CDGNS = NS.CODIGO AND SITUACION IN('S','A') AND SUBSTR(CICLO,1,1) <> 'D') CICLO, " +
                       "NS.CDGCO, " +
                       "PGS.SECPAGO, " +
                       "ABS(PGS.CANTIDAD) MONTO, " +
                       "PGS.ESTATUS, " +
                       "TO_CHAR(FPAGO, 'DD/MM/YYYY') FECHA, " +
                       "CMG.DESCRIPCION " +
                       "FROM NS, PAG_GAR_SIM PGS, CAT_MOVS_GAR CMG " +
                       "WHERE NS.CDGEM = '" + empresa + "' " +
                       "AND NS.CODIGO = '" + grupo + "' " +
                       "AND NS.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "AND PGS.CDGEM = NS.CDGEM " +
                       "AND PGS.CDGCLNS = NS.CODIGO " +
                       "AND PGS.CLNS = 'G' " +
                       "AND PGS.ESTATUS IN ('DE','DC','DS','DR','GP','GG') " +
                       "AND PGS.NOCHEQUE IS NULL " +
                       "AND PGS.FEXPCHEQUE >= TRUNC(SYSDATE) " +
                       "AND CMG.CODIGO = PGS.ESTATUS";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA ACTIVIDAD ECONOMICA ESPECIFICADA
    public string getInfoAnalisisEv(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT INSDOC " +
                       ",INTEGRACION " +
                       "FROM PRN_ANALISIS " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL GRUPO UTILIZANDO EL IDENTIFICADOR DE SUCURSAL Y GRUPO
    public string getInfoGrupo(int tipo, string grupo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strDir = string.Empty;
        string strLugar = string.Empty;

        if (tipo == 0 || tipo == 1)
        {
            strDir = "NS.CDGEF, " +
                     "NS.CDGMU, " +
                     "NS.CDGLO, " +
                     "NS.CDGCOL, " +
                     "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = NS.CDGEF) ENTFED, " +
                     "(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = NS.CDGEF AND MU.CODIGO = NS.CDGMU ) MUNIC, " +
                     "(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = NS.CDGEF AND LO.CDGMU = NS.CDGMU AND LO.CODIGO = NS.CDGLO) LOC, " +
                     "(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = NS.CDGEF AND COL.CDGMU = NS.CDGMU AND COL.CDGLO = NS.CDGLO AND COL.CODIGO = NS.CDGCOL) COL, " +
                     "(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = NS.CDGEF AND COL.CDGMU = NS.CDGMU AND COL.CDGLO = NS.CDGLO AND COL.CODIGO = NS.CDGCOL) CDGPOSTAL, ";
        }
        if (tipo == 0 || tipo == 2)
        {
            strLugar = "NS.CALLE, " +
                       "NS.DOMCDGEF, " +
                       "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = NS.DOMCDGEF) DOMENTFED, " +
                       "NS.DOMCDGMU, " +
                       "(SELECT NOMBRE FROM MU WHERE MU.CDGEF = NS.DOMCDGEF AND MU.CODIGO = NS.DOMCDGMU) DOMMUNIC, " +
                       "NS.DOMCDGLO, " +
                       "(SELECT NOMBRE FROM LO WHERE LO.CDGEF = NS.DOMCDGEF AND LO.CDGMU = NS.DOMCDGMU AND LO.CODIGO = NS.DOMCDGLO) DOMLOC, " +
                       "NS.DOMCDGCOL, " +
                       "(SELECT NOMBRE FROM COL WHERE COL.CDGEF = NS.DOMCDGEF AND COL.CDGMU = NS.DOMCDGMU AND COL.CDGLO = NS.DOMCDGLO AND COL.CODIGO = NS.DOMCDGCOL) DOMCOL, " +
                       "(SELECT CDGPOSTAL FROM COL WHERE COL.CDGEF = NS.DOMCDGEF AND COL.CDGMU = NS.DOMCDGMU AND COL.CDGLO = NS.DOMCDGLO AND COL.CODIGO = NS.DOMCDGCOL) DOMCODPOSTAL, ";
        }

        string query = "SELECT NS.CODIGO, NS.NOMBRE, NS.CDGCO, " +
                       "TO_CHAR(NS.FORMACION,'DD/MM/YYYY') FORMACION, " +
                       strDir +
                       strLugar +
                       "NS.CDGPRPE, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM PE WHERE PE.CODIGO = NS.CDGPRPE AND PE.CDGEM = '" + empresa + "') PROMOTOR, " +
                       "NS.CDGACPE, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM PE WHERE PE.CODIGO = NS.CDGACPE AND PE.CDGEM = '" + empresa + "') RECUPERADOR " +
                       "FROM NS " +
                       "WHERE NS.CDGEM = '" + empresa + "' " +
                       "AND NS.CODIGO = '" + grupo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRESTAMO ESPECIFICADO POR LOS PARAMETROS DE CONSULTA
    public string getInfoCredito(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRN.*, " +
                       "TO_CHAR(PRN.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(PRN.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                       "(SELECT NVL(SUM(PRC.CANTAUTOR),0) " +
                            "FROM PRC " +
                            "WHERE CDGEM = PRN.CDGEM " +
                            "AND CDGNS = PRN.CDGNS " +
                            "AND CICLO = PRN.CICLO " +
                            "AND CLNS = 'G' " +
                            "AND SITUACION = 'D') CANTDEVOL, " +
                       "(SELECT NVL(SUM(MP.CANTIDAD),0) " +
                            "FROM MP " +
                            "WHERE CDGEM = PRN.CDGEM " +
                            "AND CDGCLNS = PRN.CDGNS " +
                            "AND CLNS = 'G' " +
                            "AND CICLO = PRN.CICLO " +
                            "AND CONCILIADO IN ('C','A','D') " +
                            "AND TIPO = 'Dv' " +
                            "AND ESTATUS <> 'E' ) SUMADEV, " +
                       "(SELECT COUNT(CDGCL) FROM PRC WHERE CDGEM = PRN.CDGEM AND CDGNS = PRN.CDGNS AND CICLO = PRN.CICLO AND SITUACION = PRN.SITUACION) NUMINT " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL CREDITO COMUNAL RELACIONADO
    public string getInfoPrnRelac(string grupo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRN.CDGTPC " +
                       ",PRN.CDGNS " +
                       ",PRN.CICLO " +
                       "FROM PRC, PRN " +
                       "WHERE PRC.CDGEM = '" + empresa + "' " +
                       "AND PRC.CDGCL IN (SELECT CDGCL FROM CN WHERE CDGEM = '" + empresa + "' AND CDGNS = '" + grupo +"' AND ESTATUS = 'A' AND FIN IS NULL) " +
                       "AND PRC.CLNS = 'G' "  +
                       "AND PRC.SITUACION = 'E' " +
                       "AND PRC.CANTENTRE > 0 " +
                       "AND PRN.CDGEM = PRC.CDGEM " +
                       "AND PRN.CDGNS = PRC.CDGNS " +
                       "AND PRN.CICLO = PRC.CICLO " +
                       "AND PRN.SITUACION = 'E' " +
                       "AND PRN.CANTENTRE > 0 " +
                       "AND PRN.CDGTPC = '01' " +
                       "GROUP BY PRN.CDGTPC, PRN.CDGNS, PRN.CICLO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL ACREDITADO
    public string getInfoSolic(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SN.*, " +
                       "TO_CHAR(SN.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SN.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                       "PR.CDGTPCREL, " +
                       "PR.CLNSREL, " +
                       "PR.CDGCLNSREL, " +
                       "PR.CICLOREL " +
                       "FROM SN, PRN_RELAC PR " +
                       "WHERE SN.CDGEM = '" + empresa + "' " +
                       "AND SN.CDGNS = '" + grupo + "' " +
                       "AND SN.CICLO = '" + ciclo + "' " +
                       "AND PR.CDGEM(+) = SN.CDGEM " +
                       "AND PR.CDGCLNS(+) = SN.CDGNS " +
                       "AND PR.CICLO(+) = SN.CICLO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA MESA DIRECTIVA DEL GRUPO
    public string getMesaDirectiva(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRESIDENTE, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM CL WHERE CDGEM = PRN.CDGEM AND CODIGO = PRN.PRESIDENTE) NOMPRES, " +
                       "TESORERO, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM CL WHERE CDGEM = PRN.CDGEM AND CODIGO = PRN.TESORERO) NOMTESO, " +
                       "SECRETARIO, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM CL WHERE CDGEM = PRN.CDGEM AND CODIGO = PRN.SECRETARIO) NOMSEC " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL NUMERO DE INTEGRANTES QUE PODRIAN INTEGRAR UNA SOLICITUD
    public string getNumeroIntGrupo(string grupo)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string xml = "";

        string query = "SELECT COUNT(CDGCL) NUMINT " +
                       "FROM CN " +
                       "WHERE CN.CDGEM = '" + empresa + "' " +
                       "AND CN.CDGNS = '" + grupo + "' " +
                       "AND CN.ESTATUS = 'A' " +
                       "AND CN.INICIO <= TRUNC(SYSDATE) " +
                       "AND CN.FIN IS NULL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION DE REGISTROS DE CHEQUES DE DESEMBOLSO O GARANTIAS 
    public string getReimpCheques(string tipo, string grupo, string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        //TIPO = D Consulta de cheques de desembolso
        //TIPO = G Consulta de movimientos de garantia del grupo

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
                    "AND PRC.CDGNS =   '" + grupo + "' " +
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
                    "AND PGS.CDGCLNS = '" + grupo + "' " +
                    "AND PGS.CLNS = 'G' " +
                    "AND PGS.ESTATUS <> 'CA' " +
                    "AND TRUNC(PGS.FEXP) >= TRUNC(SYSDATE - 1) " +
                    "AND PGS.NOCHEQUE IS NOT NULL " +
                    "AND CMG.CODIGO = PGS.ESTATUS " +
                    "AND NS.CDGEM = PGS.CDGEM " +
                    "AND NS.CODIGO = PGS.CDGCLNS " +
                    "AND NS.CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                    "ORDER BY PGS.FPAGO, PGS.NOCHEQUE";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE CONSULTA EL SALDO DE CAPITAL E INTERES DEL GRUPO EN DETERMINADO CICLO
    public string getSaldoGrupo(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SALDOCAPITALPRN(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, PRN.CANTENTRE, PRN.TASA, PRN.PLAZO, PRN.PERIODICIDAD, PRN.CDGMCI, PRN.INICIO, PRN.DIAJUNTA, PRN.MULTPER, PRN.PERIGRCAP, PRN.PERIGRINT, PRN.DESFASEPAGO, PRN.CDGTI, PRN.MODOAPLIRECA, TRUNC(SYSDATE), NULL, 'N') CAPITAL " +
                       ",FNSDOINTERES(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, TRUNC(SYSDATE)) INTERES " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE SIMULA EL MONTO A PAGAR EN UNA FECHA DETERMINADA
    public string getSimulacion(string grupo, string ciclo, string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT (FNCALMORATORIOS(PRN.CDGEM,PRN.CDGNS,PRN.CICLO,'G','" + fecha + "') " +
                       "+ CASE WHEN SALDOVENCIDOCAPITALPRN(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, PRN.CANTENTRE, PRN.TASA, PRN.PLAZO, PRN.PERIODICIDAD, PRN.CDGMCI, PRN.INICIO, PRN.DIAJUNTA, PRN.MULTPER, PRN.PERIGRCAP, PRN.PERIGRINT, PRN.DESFASEPAGO, PRN.CDGTI, PRN.MODOAPLIRECA,'" + fecha + "', NULL, 'S') > 0 THEN " +
                       "SALDOVENCIDOCAPITALPRN(PRN.CDGEM, PRN.CDGNS, PRN.CICLO, PRN.CANTENTRE, PRN.TASA, PRN.PLAZO, PRN.PERIODICIDAD, PRN.CDGMCI, PRN.INICIO, PRN.DIAJUNTA, PRN.MULTPER, PRN.PERIGRCAP, PRN.PERIGRINT, PRN.DESFASEPAGO, PRN.CDGTI, PRN.MODOAPLIRECA,'" + fecha + "', NULL, 'S') " +
                       "ELSE 0 END) TOTAL_A_PAGAR " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND SITUACION = 'E'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA SITUACION DEL PRESTAMO, VERIFICANDO QUE SE ENCUENTRE AUTORIZADO   
    public string getSituacionPres(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM PRN " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND SITUACION = 'A'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA EL TOTAL A PAGAR (INTERES GLOBAL)
    public string getTotalPagar(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT (ABS(MP.CANTIDAD) + PRN.CANTENTRE) TOTAL " +
                       "FROM MP, PRN " +
                       "WHERE MP.CDGEM = '" + empresa + "' " +
                       "AND MP.CDGCLNS = '" + grupo + "' " +
                       "AND MP.CLNS = 'G' " +
                       "AND MP.CICLO = '" + ciclo + "' " +
                       "AND MP.TIPO = 'IN' " +
                       "AND MP.CDGEM = PRN.CDGEM " +
                       "AND MP.CDGCLNS = PRN.CDGNS " +
                       "AND MP.CICLO = PRN.CICLO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
