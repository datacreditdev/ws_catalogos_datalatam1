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
public class InfoRegistro
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    private string cdgEmpresa;

    public InfoRegistro()
    {
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE A LA CUENTA BANCARIA
    public string getCodigoCtaBancaria()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD((TO_NUMBER(NVL(MAX(CODIGO),0)) + 1),2,'0') CDGCB " +
                       "FROM CB " +
                       "WHERE CDGEM = '" + empresa + "' ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE A LA DISPOSICION
    public string getCodigoDisposicion(string orgFond, string lineaCred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LC.PLAZO " +
                       ",LC.PAGOCAP " +
                       ",LC.PAGOINT " +
                       ",LC.GRACIACAP " +
                       ",LC.GRACIAINT " +
                       ",(SELECT LPAD(NVL(MAX(TO_NUMBER(D.CODIGO)),0) + 1,3,'0') " +
                         "FROM DISPOSICION D " +
                         "WHERE D.CDGEM = LC.CDGEM " +
                         "AND D.CDGORF = LC.CDGORF " +
                         "AND D.CDGLC = LC.CODIGO) CDGDISP " +
                       "FROM LC " +
                       "WHERE LC.CDGEM = '" + empresa + "' " +
                       "AND LC.CDGORF = '" + orgFond + "' " +
                       "AND LC.CODIGO = '" + lineaCred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE AL FIDEICOMISO
    public string getCodigoFideicomiso()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD(NVL(MAX(TO_NUMBER(CODIGO)),0) + 1,4,'0') CDGFID " +
                       "FROM FIDEICOMISO " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE A LA LINEA DE CREDITO
    public string getCodigoLineaCred(string orgFond)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD(NVL(MAX(TO_NUMBER(CODIGO)),0) + 1,3,'0') CDGLC " +
                       "FROM LC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGORF = '" + orgFond + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE A LA ORGANIZACION FONDEADORA
    public string getCodigoOrgFond()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD(NVL(MAX(TO_NUMBER(CODIGO)),0) + 1,4,'0') CDGORF " +
                       "FROM ORF " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE A LA SUCURSAL BANCARIA
    public string getCodigoSucBancaria(string instBanc)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD((TO_NUMBER(NVL(MAX(CODIGO),0)) + 1),4,'0') CDGSB " +
                       "FROM SB " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGIB = '" + instBanc + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getEncTablaAmort(string grupo, string ciclo, string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT prn.cdgns,ns.nombre,prn.ciclo,Prn.inicio,prn.plazo " +
                       ",PagoVencidoCapitalPrN(PrN.CdgEm,  PRN.CdgNs, PrN.Ciclo,PrN.CantEntre, PrN.Tasa, PrN.Plazo,PrN.Periodicidad, PrN.CdgMCI, Prn.Inicio, Prn.DiaJunta,Prn.MULTPER, PrN.PeriGrCap, PrN.PeriGrInt, PrN.DesfasePago, PrN.CdgTI,PrN.ModoApliReca,TO_CHAR('" + fecha + "'),null,'S') as deudavencida " +
                       ",PAGADOCAPITALPRN (Prn.CdgEm, PrN.CdgNS, PrN.Ciclo, PrN.CdgMci, TO_CHAR('" + fecha + "'),'S') as Cantidad " +
                       ",SaldoVencidoCapitalPrN(PrN.CdgEm,PrN.CdgNS, PrN.Ciclo, PrN.CantEntre, PrN.Tasa, PrN.Plazo, PrN.Periodicidad, PrN.CdgMCI, PrN.Inicio,PrN.DiaJunta, PrN.MULTPER, PrN.PeriGrCap, PrN.PeriGrInt, PrN.DesFasePago, PrN.CdgTi, PrN.ModoApliReca,TO_CHAR('" + fecha + "'), null, 'S' ) AS saldo " +
                       ",ns.cdgco, co.nombre as coordinacion, co.cdgrg, rg.nombre as region, pe.codigo " +
                       ",NVL(TRIM(pe.nombre1),'') || ' ' || NVL(TRIM(pe.nombre2),'') || ' ' || NVL(TRIM(pe.primape),'')|| ' ' || NVL(TRIM(pe.segape),'') NOMBREASESOR " +
                       ",round((round(decode(nvl(PRN.periodicidad,''), 'S', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(4 * 100), " +
                                                                      "'Q', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0) * 15)/(30 * 100), " +
                                                                      "'C', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(2 * 100), " +
                                                                      "'M', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(100), " +
                                                                      "'',  ''),0)) / PRN.PLAZO,2) Pago " +
                       ",PRN.PERIODICIDAD " +
                       ",DECODE(NVL(PRN.PERIODICIDAD,''), " +
                                "'S', FLOOR((TO_DATE('" + fecha + "') - PRN.INICIO) / 7), " +
                                "'Q', FLOOR((TO_DATE('" + fecha + "') - PRN.INICIO) / 15), " +
                                "'C', FLOOR((TO_DATE('" + fecha + "') - PRN.INICIO) / 14), " +
                                "'M', FLOOR((TO_DATE('" + fecha + "') - PRN.INICIO) / 30)) PERITRAN " +
                       ",FLOOR(PAGADOCAPITALPRN (Prn.CdgEm, PrN.CdgNS, PrN.Ciclo, PrN.CdgMci, TO_CHAR('" + fecha + "'),'S') / round((round(decode(nvl(PRN.periodicidad,''), 'S', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(4 * 100), " +
                                                                                                                    "'Q', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0) * 15)/(30 * 100), " +
                                                                                                                    "'C', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(2 * 100), " +
                                                                                                                    "'M', nvl(PRN.cantentre,0) + (nvl(PRN.tasa,0) * nvl(PRN.plazo,0) * nvl(PRN.cantentre,0))/(100), " +
                                                                                                                    "'',  ''),0)) / PRN.PLAZO,2)) AS PERIPAG " +
                       "FROM PRN, CO, RG, PE, NS " +
                       "WHERE PRN.CDGEM = '" + empresa + "' " +
                       "AND CO.CDGEM = PRN.CDGEM " +
                       "AND CO.CODIGO = PRN.CDGCO " +
                       "AND CO.CDGEM = RG.CDGEM " +
                       "AND CO.CDGRG = RG.CODIGO " +
                       "AND NS.CDGEM = PRN.CDGEM " +
                       "AND NS.CODIGO = PRN.CDGNS " +
                       "AND PRN.CDGEM = PE.CDGEM " +
                       "AND PRN.CDGOCPE = PE.CODIGO " +
                       "AND PRN.CDGNS = '" + grupo + "' " +
                       "AND PRN.CICLO = '" + ciclo + "' " +
                       "AND PRN.CANTENTRE > 0 " +
                       "AND PRN.INICIO >= '01/08/2009' " +
                       "AND PRN.INICIO <= '" + fecha + "' " +
                       "AND PRN.SITUACION <> ('A') " +
                       "AND PRN.SITUACION <> ('T') ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL GIRO 
    public string getInfoActividad(string sector, string giro, string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM AE " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGSE = '" + sector + "' " +
                       "AND CDGGI = '" + giro + "' " +
                       "AND CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL ACTIVO
    public string getInfoActivo(string clave, string alias, string fecha, string fechaFin, string moneda, string asesor)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strClave = string.Empty;
        string strAlias = string.Empty;
        string strFecha = string.Empty;
        string strMoneda = string.Empty;
        string strAsesor = string.Empty;

        if (clave != null && clave != "")
            strClave = "AND UPPER(SUP.CLAVE) LIKE '%" + clave + "%' ";

        if (alias != null && alias != "")
            strAlias = "AND UPPER(SUP.ALIAS) LIKE '%" + alias + "%' ";

        if (fecha != "")
            strFecha = "AND SUP.FECHA BETWEEN '" + fecha + "' AND '" + fechaFin + "' ";

        if (moneda != null && moneda != "")
            strMoneda = "AND PRC.CDGMO = '" + moneda + "' ";

        if (asesor != null && asesor != "")
            strAsesor = "AND PE.CODIGO = '" + asesor + "' ";

        string query = "SELECT PRC.CDGCLNS CODIGO " +
                       ",PRC.CICLO " +
                       ",PRC.CLNS " +
                       ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                       ",TO_CHAR(FNFECHASIGPAGO(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.PLAZO),'DD/MM/YYYY') FIN " +
                       ",PRC.CANTENTRE " +
                       ",PRC.TASA " +
                       ",ROUND((PRC.TASA * 12),2) TASAANUAL " +
                       ",(SELECT DESCRIPCION FROM TI WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGTI) TASAREF " +
                       ",PRC.MARGENAPL " +
                       ",ROUND(PRC.MARGENINT,2) MARGENINT " +
                       ",PRC.PLAZO " +
                       ",(SELECT NOMBRE FROM TCR WHERE CDGEM = PCR.CDGEM AND CODIGO = PCR.CDGTCR) TIPOCREDITO " +
                       ",'-' GARANTIA " +
                       ",PRC.CDGFID " +
                       ",PRC.CDGSUP " +
                       ",SUP.CLAVE " +
                       ",SUP.ALIAS " +
                       ",TO_CHAR(SUP.FECHA,'DD/MM/YYYY') FECSUP " +
                       ",DECODE(PRC.PERIODICIDAD,'S','SEMANAL','C','CATORCENAL','Q','QUINCENAL','M','MENSUAL') PERIODICIDADCAP " +
                       ",DECODE(PRC.PERIODICIDAD,'S','SEMANAL','C','CATORCENAL','Q','QUINCENAL','M','MENSUAL') PERIODICIDAD " +
                       ",TO_CHAR((SELECT MIN(FECHA_PAGO) FROM TBL_AMORT WHERE CDGEM = PRC.CDGEM AND CDGCLNS = PRC.CDGCLNS AND CICLO = PRC.CICLO AND CLNS = PRC.CLNS AND FECHA_PAGO > TRUNC(SYSDATE)),'DD/MM/YYYY') FPROXPAGO " +
                       ",NVL((SELECT CD.SDO_CAPITAL FROM TBL_CIERRE_DIA CD WHERE CD.CDGEM = PRC.CDGEM AND CD.CDGCLNS = PRC.CDGCLNS AND CD.CICLO = PRC.CICLO AND CD.CLNS = PRC.CLNS AND CD.FECHA_CALC = (SELECT MAX(A.FECHA_CALC) FROM TBL_CIERRE_DIA A WHERE A.CDGEM = PRC.CDGEM AND A.CDGCLNS = PRC.CDGCLNS AND A.CICLO = PRC.CICLO AND A.CLNS = PRC.CLNS)),PRC.CANTENTRE) SDO_CAPITAL " +
                       ",NVL((SELECT CD.SDO_INTERES FROM TBL_CIERRE_DIA CD WHERE CD.CDGEM = PRC.CDGEM AND CD.CDGCLNS = PRC.CDGCLNS AND CD.CICLO = PRC.CICLO AND CD.CLNS = PRC.CLNS AND CD.FECHA_CALC = (SELECT MAX(A.FECHA_CALC) FROM TBL_CIERRE_DIA A WHERE A.CDGEM = PRC.CDGEM AND A.CDGCLNS = PRC.CDGCLNS AND A.CICLO = PRC.CICLO AND A.CLNS = PRC.CLNS)),0) SDO_INTERES " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMACRED " +
                       ",NOMBREC(NULL, NULL, 'I', 'N', PE.NOMBRE1, PE.NOMBRE2, PE.PRIMAPE, PE.SEGAPE) NOMASESOR " +
                       ",(SELECT NOMBRE FROM MO WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGMO) DENOMINACION " +
                       ",CL.CONTACTO1 " +
                       ",CL.TELCON1 " +
                       ",CL.EMAILCON1 " +
                       ",CL.CONTACTO2 " +
                       ",CL.TELCON2 " +
                       ",CL.EMAILCON2 " +
                       "FROM PRC, SUPLEMENTO SUP, PE, CL, PCR " +
                       "WHERE PRC.CDGEM = '" + empresa + "' " +
                       "AND PRC.CDGOCPE NOT IN ('IDPR') " +         //CONDICION QUE EXCLUYE AL EJECUTIVO DE RECURSOS PROPIOS
                       strMoneda +
                       "AND PRC.NATURALEZA = 'A' " +
                       "AND SUP.CDGEM = PRC.CDGEM " +
                       "AND SUP.CDGFID = PRC.CDGFID " +
                       "AND SUP.CODIGO = PRC.CDGSUP " +
                       strClave +
                       strAlias +
                       strFecha +
                       "AND PE.CDGEM = PRC.CDGEM " +
                       "AND PE.CODIGO = PRC.CDGOCPE " +
                       strAsesor +
                       "AND CL.CDGEM = PRC.CDGEM " +
                       "AND CL.CODIGO = PRC.CDGCL " +
                       "AND PCR.CDGEM = PRC.CDGEM " +
                       "AND PCR.CDGTPC = PRC.CDGTPC " +
                       "AND PCR.CODIGO = PRC.CDGPCR " +
                       "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA ALERTA DE PLD CONSULTADA
    public string getInfoAlertaPLD(string fecha, string sec)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryTipo = string.Empty;
        string empresa = cdgEmpresa;

        string query = "SELECT PA.* " +
                       ",TO_CHAR(PA.ALTA,'DD/MM/YYYY') FALTA " +
                       ",CASE WHEN PA.CDGCL IS NOT NULL THEN " +
                       "    NOMBREC(PA.CDGEM,PA.CDGCL,'I','N',NULL,NULL,NULL,NULL) " +
                       "END NOMCL " +
                       ",CASE WHEN PA.CDGPE IS NOT NULL THEN " +
                       "    (SELECT NOMBREC(NULL,NULL,'I','N',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM PE WHERE CDGEM = PA.CDGEM AND CODIGO = PA.CDGPE) " +
                       "END NOMPE " +
                       "FROM PLD_ALERTA PA " +
                       "WHERE PA.CDGEM = '" + empresa + "' " +
                       "AND PA.ALTA = '" + fecha + "' " +
                       "AND PA.SECUENCIA = '" + sec + "' ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LOS BANCOS
    public string getInfoBanco(int tipo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryTipo = string.Empty;
        string empresa = cdgEmpresa;

        //tipo = 0 Realiza la consulta considerando cuentas dispersoras
        //tipo = 1 Realiza la consulta considerando cuentas receptoras
        if (tipo == 0)
            queryTipo = "AND CB.TIPO = 'P' ";
        else if (tipo == 1)
            queryTipo = "AND CB.TIPO = 'D' ";

        string query = "SELECT DISTINCT IB.CODIGO, " +
                       "IB.NOMBRE BANCO " +
                       "FROM CB, IB " +
                       "WHERE CB.CDGEM = '" + empresa + "' " +
                       "AND IB.CDGEM = CB.CDGEM " +
                       "AND IB.CODIGO = CB.CDGIB " +
                       queryTipo +
                       "AND CB.ACTIVO = 'S' " +
                       "ORDER BY IB.NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA CHEQUERA INDICADA
    public string getInfoChequera(string cuenta, string coord, string chequera)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string queryChq = string.Empty;
        string xml = "";

        if (chequera != "")
            queryChq = "AND CH.CODIGO = '" + chequera + "'";

        string query = "SELECT CH.*, " +
                       "TO_CHAR(CH.FALTA, 'DD/MM/YYYY') FECALTA " +
                       "FROM CHEQUERA CH " +
                       "WHERE CH.CDGEM = '" + empresa + "' " +
                       "AND CH.CDGCB = '" + cuenta + "' " +
                       "AND CH.CDGCO = '" + coord + "' " +
                       queryChq;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL CICLO DEL PRODUCTO DE CREDITO
    public string getInfoCiclo(string tipoProd, string prod, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGTPC = '" + tipoProd + "' " +
                       "AND CDGPCR = '" + prod + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA COLONIA
    public string getInfoCol(string entFed, string munic, string localidad, string colonia)
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT * " +
                       "FROM COL " +
                       "WHERE CDGEF = '" + entFed + "' " +
                       "AND CDGMU = '" + munic + "' " +
                       "AND CDGLO = '" + localidad + "' " +
                       "AND CODIGO = '" + colonia + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA INFORMACION GRUPAL DEL CONTROL DE PAGOS
    public string getInfoControlPagos(int tipo, string grupo, string ciclo, string fecha, string sec, string usuario)
    {
        DataSet dcont = new DataSet();
        DataSet dref = new DataSet();
        int iRes;
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        //Tipo = 1 Indica que se trata de un registro nuevo
        //Tipo = 2 Indica que se modificara un registro existente
        if (tipo == 1)
        {
            query = "SELECT 1 ACCION, " +
                    "PRN.CDGNS, " +
                    "PRN.CICLO, " +
                    "PRN.INICIO, " +
                    "DECODE(NVL(PRN.PERIODICIDAD,''), " +
                                                "'S', PRN.INICIO + (7 * NVL(PRN.PLAZO,0)), " +
                                                "'Q', PRN.INICIO + (15 * NVL(PRN.PLAZO,0)), " +
                                                "'C', PRN.INICIO + (14 * NVL(PRN.PLAZO,0)), " +
                                                "'M', PRN.INICIO + (30 * NVL(PRN.PLAZO,0)), " +
                                                "'', '') FECHAFIN, " +
                    "NS.NOMBRE GRUPO, " +
                    "NOMBREC(NULL,NULL,'I','N',A.NOMBRE1,A.NOMBRE2,A.PRIMAPE,A.SEGAPE) NOMBREGERENTE, " +
                    //"NOMBREC(NULL, NULL, 'I', 'N', B.NOMBRE1, B.NOMBRE2, B.PRIMAPE, B.SEGAPE) NOMBRECOORDINADOR " +
                    "NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMBREASESOR, " +
                    "CO.NOMBRE COORDINACION " +
                    "FROM PRN, NS, CO, PE, PE A " + //, PE B " +
                    "WHERE PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGNS = '" + grupo + "' " +
                    "AND PRN.CICLO = '" + ciclo + "' " +
                    "AND PRN.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = PRN.CDGEM) " +
                    "AND NS.CDGEM = PRN.CDGEM " +
                    "AND NS.CODIGO = PRN.CDGNS " +
                    "AND CO.CDGEM = NS.CDGEM " +
                    "AND CO.CODIGO = NS.CDGCO " +
                    "AND PRN.CDGEM = PE.CDGEM " +
                    "AND PRN.CDGOCPE = PE.CODIGO " +
                    "AND CO.CDGEM = A.CDGEM " +
                    "AND CO.CDGPE = A.CODIGO ";
                    //"AND PE.CDGEM = B.CDGEM " +
                    //"AND PE.CALLE = B.TELEFONO";
        }
        else if (tipo == 2)
        {
            query = "SELECT 2 ACCION, " +
                    "PRN.CDGNS, " +
                    "PRN.CICLO, " +
                    "PRN.INICIO, " +
                    "DECODE(NVL(PRN.PERIODICIDAD,''), " +
                                                "'S', PRN.INICIO + (7 * NVL(PRN.PLAZO,0)), " +
                                                "'Q', PRN.INICIO + (15 * NVL(PRN.PLAZO,0)), " +
                                                "'C', PRN.INICIO + (14 * NVL(PRN.PLAZO,0)), " +
                                                "'M', PRN.INICIO + (30 * NVL(PRN.PLAZO,0)), " +
                                                "'', '') FECHAFIN, " +
                    "NS.NOMBRE GRUPO, " +
                    "NOMBREC(NULL,NULL,'I','N',A.NOMBRE1,A.NOMBRE2,A.PRIMAPE,A.SEGAPE) NOMBREGERENTE, " +
                    //"NOMBREC(NULL, NULL, 'I', 'N', B.NOMBRE1, B.NOMBRE2, B.PRIMAPE, B.SEGAPE) NOMBRECOORDINADOR " +
                    "NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMBREASESOR, " +
                    "CO.NOMBRE COORDINACION, " +
                    "CS.PAGOTEO, " +
                    "CS.PAGOREAL, " +
                    "CS.APORT, " +
                    "CS.DEVOLUCION, " +
                    "CS.AHORRO, " +
                    "CS.MULTA, " +
                    "CS.MORA, " +
                    "CS.OBSERVACION, " +
                    "TO_CHAR(CS.FREALPAGO,'DD/MM/YYYY') FECHA, " +
                    "CS.TIPO, " +
                    "FNVIGENCIACONTROL(CS.FREALPAGO) ACTIVO " +
                    "FROM PRN, CONTROL_PAGOS CS, NS, CO, PE, PE A " + //, PE B " +
                    "WHERE PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGNS = '" + grupo + "' " +
                    "AND PRN.CICLO = '" + ciclo + "' " +
                    "AND PRN.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = PRN.CDGEM) " +
                    "AND CS.CDGEM = PRN.CDGEM " +
                    "AND CS.CDGNS = PRN.CDGNS " +
                    "AND CS.CICLO = PRN.CICLO " +
                    "AND CS.FREALPAGO = '" + fecha + "' " +
                    "AND CS.SECUENCIA = '" + sec + "' " +
                    "AND NS.CDGEM = PRN.CDGEM " +
                    "AND NS.CODIGO = PRN.CDGNS " +
                    "AND CO.CDGEM = NS.CDGEM " +
                    "AND CO.CODIGO = NS.CDGCO " +
                    "AND PRN.CDGEM = PE.CDGEM " +
                    "AND PRN.CDGOCPE = PE.CODIGO " +
                    "AND CO.CDGEM = A.CDGEM " +
                    "AND CO.CDGPE = A.CODIGO ";
                    //"AND PE.CDGEM = B.CDGEM " +
                    //"AND PE.CALLE = B.TELEFONO";
        }

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA INFORMACION DE CADA ACREDITADO DENTRO DEL CONTROL DE PAGOS
    public string getInfoControlPagosAcred(int tipo, string grupo, string ciclo, string fecha, string sec, string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        //tipo 1 indica que se debe generar un registro nuevo
        //tipo 2 indica que se consulta un registro almacenado
        if (tipo == 1)
        {
            query = "SELECT CASE WHEN PRC.CDGCL = PRN.PRESIDENTE THEN 'P' " +
                                "WHEN PRC.CDGCL = PRN.TESORERO THEN 'T' " +
                                "WHEN PRC.CDGCL = PRN.SECRETARIO THEN 'SE' " +
                                "END PUESTO, " +
                    "PRC.CDGCL, " +
                    "NOMBREC(NULL,NULL,NULL,'A',CL.NOMBRE1,CL.NOMBRE2,CL.PRIMAPE,CL.SEGAPE) CLIENTE, " +
                    "ROUND(DECODE(NVL(PRN.PERIODICIDAD,''), 'S', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(4 * 100), " +
                                    "'Q', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0) * 15)/(30 * 100), " +
                                    "'C', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(2 * 100), " +
                                    "'M', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(100), " +
                                    "'',  ''),0) TOTAL_A_PAGAR, " +
                    "PRC.CANTENTRE, " +
                    "ROUND(ROUND((ROUND(DECODE(NVL(PRN.periodicidad,''), 'S', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(4 * 100), " +
                                    "'Q', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0) * 15)/(30 * 100), " +
                                    "'C', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(2 * 100), " +
                                    "'M', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(100), " +
                                    "'',  ''),0)) / PRN.PLAZO,2),2) PARCIALIDAD " +
                    "FROM PRC, PRN, CL " +
                    "WHERE PRN.CDGEM = PRC.CDGEM " +
                    "AND PRN.CDGNS = PRC.CDGNS " +
                    "AND PRN.CICLO = PRC.CICLO " +
                    "AND PRC.CDGEM = CL.CDGEM " +
                    "AND PRC.CDGCL = CL.CODIGO " +
                    "AND PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGNS = '" + grupo + "' " +
                    "AND PRN.CICLO = '" + ciclo + "' " +
                    "AND PRN.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = PRN.CDGEM) " +
                    "AND PRC.CANTENTRE > 0 " +
                    "ORDER BY CL.PRIMAPE ASC";
        }
        else if (tipo == 2)
        {
            query = "SELECT CASE WHEN PRC.CDGCL = PRN.PRESIDENTE THEN 'P' " +
                                "WHEN PRC.CDGCL = PRN.TESORERO THEN 'T' " +
                                "WHEN PRC.CDGCL = PRN.SECRETARIO THEN 'SE' " +
                                "END PUESTO, " +
                    "PRC.CDGCL, " +
                    "NOMBREC(NULL,NULL,NULL,'A',CL.NOMBRE1,CL.NOMBRE2,CL.PRIMAPE,CL.SEGAPE) CLIENTE, " +
                    "ROUND(DECODE(NVL(PRN.PERIODICIDAD,''), 'S', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(4 * 100), " +
                                    "'Q', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0) * 15)/(30 * 100), " +
                                    "'C', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(2 * 100), " +
                                    "'M', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(100), " +
                                    "'',  ''),0) TOTAL_A_PAGAR, " +
                    "PRC.CANTENTRE, " +
                    "ROUND(ROUND((ROUND(DECODE(NVL(PRN.PERIODICIDAD,''), 'S', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(4 * 100), " +
                                    "'Q', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0) * 15)/(30 * 100), " +
                                    "'C', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(2 * 100), " +
                                    "'M', NVL(PRC.CANTENTRE,0) + (NVL(PRN.TASA,0) * NVL(PRN.PLAZO,0) * NVL(PRC.CANTENTRE,0))/(100), " +
                                    "'',  ''),0)) / PRN.PLAZO,2),2) PARCIALIDAD, " +
                    "CS.PAGOTEO, " +
                    "CS.PAGOREAL, " +
                    "CS.APORT, " +
                    "CS.DEVOLUCION, " +
                    "CS.AHORRO, " +
                    "CS.MULTA, " +
                    "DECODE(CS.ASISTENCIA, 'A', 'Asistencia', " +
                                          "'R', 'Retardo', " +
                                          "'F', 'Falta', " +
                                          "'P', 'Permiso', " +
                                          "'MP', 'Mandó Pago') ASIST " +
                    "FROM PRC, PRN, CL, CONTROL_PAGOS_ACRED CS " +
                    "WHERE PRN.CDGEM = PRC.CDGEM " +
                    "AND PRN.CDGNS = PRC.CDGNS " +
                    "AND PRN.CICLO = PRC.CICLO " +
                    "AND PRC.CDGEM = CL.CDGEM " +
                    "AND PRC.CDGCL = CL.CODIGO " +
                    "AND PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGNS = '" + grupo + "' " +
                    "AND PRN.CICLO = '" + ciclo + "' " +
                    "AND PRN.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = PRN.CDGEM) " +
                    "AND PRC.CANTENTRE > 0 " +
                    "AND CS.CDGEM = PRC.CDGEM " +
                    "AND CS.CDGNS = PRC.CDGNS " +
                    "AND CS.CICLO = PRC.CICLO " +
                    "AND CS.CDGCL = PRC.CDGCL " +
                    "AND CS.FREALPAGO = '" + fecha + "' " +
                    "AND CS.SECUENCIA = '" + sec + "' " +
                    "ORDER BY CL.PRIMAPE, CL.SEGAPE, CL.NOMBRE1 ASC";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA COORDINACION
    public string getInfoCoord(string regional, string coord)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CO.*, " +
                       "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = CO.CDGEF) ENTFED, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = CO.CDGEF AND MU.CODIGO = CO.CDGMU ) MUNIC, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = CO.CDGEF AND LO.CDGMU = CO.CDGMU AND LO.CODIGO = CO.CDGLO) LOC, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = CO.CDGEF AND COL.CDGMU = CO.CDGMU AND COL.CDGLO = CO.CDGLO AND COL.CODIGO = CO.CDGCOL) COL " +
                       "FROM CO " +
                       "WHERE CO.CDGEM = '" + empresa + "' " +
                       "AND CO.CDGRG = '" + regional + "' " +
                       "AND CO.CODIGO = '" + coord + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA CUENTA BANCARIA
    public string getInfoCuenta(int tipo, string codigo, string nombre, string usuario, string coord)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryCodigo = string.Empty;
        string queryNombre = string.Empty;
        string queryODP = string.Empty;
        string empresa = cdgEmpresa;

        //tipo = 0 Realiza la consulta sin utilizar filtros especificos de las cuentas con ODP
        //tipo = 1 Realiza la consulta utilizando el codigo de Cuenta Bancaria de las cuentas con ODP
        //tipo = 2 Realiza la consulta utilizando similitudes en el Codigo de la Cuenta y el Nombre del Banco de las cuentas con ODP
        //tipo = 3 Realiza la consulta sin utilizar filtros especificos
        //tipo = 4 Realiza la consulta utilizando el codigo de Cuenta Bancaria
        //tipo = 5 Realiza la consulta utilizando similitudes en el Codigo de la Cuenta y el Nombre del Banco
        if (tipo == 1 || tipo == 4)
            queryCodigo = "AND CB.CODIGO = '" + codigo + "' ";
        else if (tipo == 2 || tipo == 5)
        {
            if (codigo != "")
                queryCodigo = "AND CB.CODIGO LIKE '" + codigo + "%' ";
            if (nombre != "")
                queryNombre = "AND UPPER(IB.NOMBRE) LIKE UPPER('" + nombre + "%') ";
        }

        if (tipo <= 2)
            queryODP = "AND CB.NOCTACT = CB.CODIGO ";
        else if (tipo >= 3)
            queryODP = "";

        string query = "SELECT CB.CDGIB, " +
                       "CB.NUMERO, " +
                       "CB.CODIGO, " +
                       "CB.TIPO, " +
                       "IB.NOMBRE BANCO, " +
                       "NULL CANCELA, " +
                       "NULL MODIFICA, " +
                       "NOCTACT, " +
                       "CB.NOMBRE " +
                       "FROM CB, IB " +
                       "WHERE CB.CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       "AND IB.CDGEM = CB.CDGEM " +
                       "AND IB.CODIGO = CB.CDGIB " +
                       queryNombre +
                       //"AND CB.TIPO = 'P' " +
                       "AND CB.ACTIVO = 'S' " +
                       queryODP +
                       "GROUP BY CB.CDGIB, CB.NUMERO, CB.CODIGO, CB.TIPO, IB.NOMBRE, CB.NOCTACT, CB.NOMBRE " +
                       "ORDER BY CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    /*public string getInfoCuenta(int tipo, string codigo, string nombre, string usuario, string coord)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryCodigo = string.Empty;
        string queryCoord = string.Empty;
        string queryNombre = string.Empty;
        string queryODP = string.Empty;
        string empresa = cdgEmpresa;

        //tipo = 0 Realiza la consulta sin utilizar filtros especificos de las cuentas con ODP
        //tipo = 1 Realiza la consulta utilizando el codigo de Cuenta Bancaria de las cuentas con ODP
        //tipo = 2 Realiza la consulta utilizando similitudes en el Codigo de la Cuenta y el Nombre del Banco de las cuentas con ODP
        //tipo = 3 Realiza la consulta sin utilizar filtros especificos
        //tipo = 4 Realiza la consulta utilizando el codigo de Cuenta Bancaria
        //tipo = 5 Realiza la consulta utilizando similitudes en el Codigo de la Cuenta y el Nombre del Banco
        if(tipo == 1 || tipo == 4)
            queryCodigo = "AND CB.CODIGO = '" + codigo + "' ";
        else if (tipo == 2 || tipo == 5)
        {
            if (codigo != "")
                queryCodigo = "AND CB.CODIGO LIKE '" + codigo + "%' ";
            if (nombre != "")
                queryNombre = "AND UPPER(IB.NOMBRE) LIKE UPPER('" + nombre + "%') ";
        }
        //Condicion de sucursal especifica
        if(coord != null)
            queryCoord = "AND CH.CDGCO = '" + coord + "' ";

        if (tipo <= 2)
            queryODP = "AND CB.NOCTACT = CB.CODIGO ";
        else if(tipo >= 3)
            queryODP = "";

        string query = "SELECT CB.CDGIB, " +
                       "CB.NUMERO, " +
                       "CB.CODIGO, " +
                       "CB.TIPO, " +
                       "IB.NOMBRE AS BANCO, " +
                       "CASE WHEN CB.CODIGO = '01' THEN 1 " +
                            "WHEN CB.CODIGO = '04' THEN 1 " +
                            "END CANCELA, " +
                       "CASE WHEN CB.CODIGO = '01' THEN 1 " +
                            "WHEN CB.CODIGO = '04' THEN 0 " +
                            "END MODIFICA, " +
                       "NOCTACT " +
                       "FROM CB, IB, CHEQUERA CH " +
                       "WHERE CB.CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       "AND CH.CDGEM = CB.CDGEM " +
                       "AND CH.CDGCB = CB.CODIGO " +
                       "AND CH.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = CH.CDGEM) " +
                       queryCoord +                        
                       "AND CH.ESTATUS = 'A' " + 
                       "AND IB.CDGEM = CB.CDGEM " +
                       "AND IB.CODIGO = CB.CDGIB " +
                       queryNombre +
                       "AND CB.TIPO = 'P' " +
                       "AND CB.ACTIVO = 'S' " +
                       queryODP +
                       "GROUP BY CB.CDGIB, CB.NUMERO, CB.CODIGO, CB.TIPO, IB.NOMBRE, CB.NOCTACT " +
                       "ORDER BY CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }*/

    //EXTRAE LA INFORMACION DE LA CUENTA BANCARIA UTILIZADA EN EL CONTROL DE MANTENIMIENTO
    public string getInfoCuentaBancaria(string instBanc, string sucBanc, string ctaBanc)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CB " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGIB = '" + instBanc + "' " +
                       "AND CDGSB = '" + sucBanc + "' " +
                       "AND CODIGO = '" + ctaBanc + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA CUENTA BANCARIA UTILIZADA PARA UTILIZAR EL MANTENIMIENTO DE CHEQUERAS
    public string getInfoCuentaChequera(string ctaBanc)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string queryCodigo = string.Empty;
        string queryCoord = string.Empty;
        string queryNombre = string.Empty;
        string queryODP = string.Empty;
        string empresa = cdgEmpresa;

        string query = "SELECT CB.CDGIB, " +
                       "CB.NUMERO, " +
                       "CB.CODIGO, " +
                       "CB.TIPO, " +
                       "IB.NOMBRE BANCO, " +
                       "NULL CANCELA, " +
                       "NULL MODIFICA, " +
                       "NOCTACT " +
                       "FROM CB, IB " +
                       "WHERE CB.CDGEM = '" + empresa + "' " +
                       "AND CB.CODIGO = '" + ctaBanc + "' " +
                       "AND IB.CDGEM = CB.CDGEM " +
                       "AND IB.CODIGO = CB.CDGIB " +
                       //"AND CB.TIPO = 'P' " +
                       "AND CB.ACTIVO = 'S' " +
                       "GROUP BY CB.CDGIB, CB.NUMERO, CB.CODIGO, CB.TIPO, IB.NOMBRE, CB.NOCTACT " +
                       "ORDER BY CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL DESTINO DE LOS RECURSOS SELECCIONADO
    public string getInfoDestinoRec(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_DESTINO_REC " +
                       "WHERE CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA DISPOSICION
    public string getInfoDisposicion(string orgFond, string lineaCred, string disp, string fecSaldo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strFunc = string.Empty;

        if (fecSaldo != null || fecSaldo != "")
            strFunc = "FNMARCADISPOSICION(D.CDGEM,D.CDGORF,D.CDGLC,D.CODIGO,'" + fecSaldo + "') ";
        else
            strFunc = "FNMARCADISPOSICION(D.CDGEM,D.CDGORF,D.CDGLC,D.CODIGO) ";


        string query = "SELECT D.* " +
                       "," + strFunc + " MARCADO " +
                       ",D.CANTIDAD - " + strFunc + " SALDO " +
                       ",TO_CHAR(D.FDISPOSICION, 'DD/MM/YYYY') FDISP " +
                       ",LC.MONTOMAX " +
                       ",TO_CHAR(LC.OTORGADA,'DD/MM/YYYY') FINICIO " +
                       ",TO_CHAR(ADD_MONTHS(LC.OTORGADA,LC.PERIODOREP),'DD/MM/YYYY') FFIN " +
                       ",(SELECT NVL(MAX(FREPSDO),'') " +
                         "FROM PRC_FONDEO_FINAL " +
                         "WHERE CDGEM = D.CDGEM " +
                         "AND CDGORF = D.CDGORF " +
                         "AND CDGLC = D.CDGLC " +
                         "AND CDGDISP = D.CODIGO) FENVIO " +
                       "FROM DISPOSICION D, LC " +
                       "WHERE D.CDGEM = '" + empresa + "' " +
                       "AND D.CDGORF = '" + orgFond + "' " +
                       "AND D.CDGLC = '" + lineaCred + "' " +
                       "AND D.CODIGO = '" + disp + "' " +
                       "AND LC.CDGEM = D.CDGEM " +
                       "AND LC.CDGORF = D.CDGORF " +
                       "AND LC.CODIGO = D.CDGLC";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA ENTIDAD FEDERATIVA
    public string getInfoDocumento(string codigo, string repo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CL_DOC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + codigo + "' " +
                       "AND REPO = '" + repo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA ENTIDAD FEDERATIVA
    public string getInfoEntidad(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM EF " +
                       "WHERE CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL FIDEICOMISO SELECCIONADO
    public string getInfoFideicomiso(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT FID.* " +
                       ",TO_CHAR(FECHA,'DD/MM/YYYY') FECFID " +
                       "FROM FIDEICOMISO FID " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL GIRO 
    public string getInfoGiro(string giro)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM GI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + giro + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL GIRO 
    public string getInfoGiro(string sector, string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM GI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGSE = '" + sector + "' " +
                       "AND CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA LINEA DE CREDITO
    public string getInfoLineaCred(string orgFond, string lineaCred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LC.* " +
                       ",TO_CHAR(LC.OTORGADA, 'DD/MM/YYYY') FOTORGADA " +
                       "FROM LC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGORF = '" + orgFond + "' " +
                       "AND CODIGO = '" + lineaCred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA LOCALIDAD
    public string getInfoLoc(string entFed, string munic, string localidad)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM LO " +
                       "WHERE CDGEF = '" + entFed + "' " +
                       "AND CDGMU = '" + munic + "' " +
                       "AND CODIGO = '" + localidad + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA DISPOSICION
    public string getInfoMunicDisp(string orgFond, string lineaCred, string disp)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT MD.CDGEF " +
                       ",EF.NOMBRE NOMEF " +
                       ",MD.CDGMU " +
                       ",MU.NOMBRE NOMMU " +
                       "FROM MU_DISP MD, EF, MU " +
                       "WHERE MD.CDGEM = '" + empresa + "' " +
                       "AND MD.CDGORF = '" + orgFond + "' " +
                       "AND MD.CDGLC = '" + lineaCred + "' " +
                       "AND MD.CDGDISP = '" + disp + "' " +
                       "AND EF.CODIGO = MD.CDGEF " +
                       "AND MU.CDGEF = MD.CDGEF " +
                       "AND MU.CODIGO = MD.CDGMU";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA DISPOSICION
    public string getInfoNivelRiesgoAcred(string cdgcl, string fecha)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT (SELECT NOMBRE FROM PAI WHERE CODIGO = NR.CDGEF) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'UG') || ')' UBICACION " +
                       ",(SELECT DESCRIPCION FROM CAT_TIPO_PERSONA WHERE CODIGO = NR.CDGTIPOPERS) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'TP') || ')' TIPOPERS " +
                       ",(SELECT  NOMBRE FROM TPC WHERE CDGEM = NR.CDGEM AND CODIGO = NR.CDGTPC) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'TC') || ')' TIPOCRED " +
                       ",(SELECT DESCRIPCION FROM CAT_ORIGEN_REC WHERE CODIGO = NR.CDGORIREC) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'OR') || ')' ORIGEN " +
                       ",(SELECT DESCRIPCION FROM CAT_DESTINO_REC WHERE CODIGO = NR.CDGDESREC) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'DR') || ')' DESTINO " +
                       ",(SELECT NOMBRE FROM PI WHERE CDGEM = NR.CDGEM AND CDGCL = NR.CDGCLNS) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'AE') || ')' ACTECO " +
                       ",(SELECT CR.DESCRIPCION FROM CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE TC.CLAVE = 'UN' AND TC.CODIGO = '10' AND CR.CDGTIPOCRIT = TC.CODIGO) || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'UN') || ')' UBICNEG " + 
                       ",NR.MONTO || " +
                       "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'MC') || ')' MONTO " +
                       ",CASE WHEN NR.HISTORIAL IS NOT NULL THEN " +
                            "NR.HISTORIAL || ' Ciclo(s)' || " +
                            "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'HS') || ')' " +
                       "ELSE " +
                            "'' " +
                       "END HISTORIAL " +
                       ",CASE WHEN NR.ANTACT IS NOT NULL THEN " +
                            "NR.ANTACT || ' Año(s)' || " +
                            "(SELECT ' - (VALOR = ' || VALORPONDERADO FROM FACTOR_RIESGO_DETALLE FR, CAT_CRITERIO_RIESGO CR, CAT_TIPO_CRITERIO TC WHERE FR.CDGEM = NR.CDGEM AND FR.CDGCLNS = NR.CDGCLNS AND FR.CICLO = NR.CICLO AND FR.CLNS = NR.CLNS AND FR.CDGCL = NR.CDGCL AND CR.CODIGO = FR.CDGCRIT AND TC.CODIGO = CR.CDGTIPOCRIT AND TC.CLAVE = 'AA') || ')' " +
                       "ELSE " +
                            "'' " +
                       "END ANTACT " +
                       ",CR.RIESGO NIVEL " +
                       "FROM NIVEL_RIESGO NR, CAT_RIESGO CR " +
                       "WHERE NR.CDGEM = '" + empresa + "' " +
                       "AND NR.CDGCL = '" + cdgcl + "' " +
                       "AND TRUNC(NR.FREGISTRO) = '" + fecha + "' " +
                       "AND CR.CODIGO = NR.CDGRIESGO " +
                       "AND CR.TIPO = 'NR'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getInfoOpRelevantes()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM PARAMS_OPER " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA ORGANIZACION FONDEADORA SELECCIONADA
    public string getInfoOrgFond(string orgFond)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT ORF.* " +
                       ",(SELECT NOMBRE FROM EF WHERE CODIGO = ORF.CDGEF) ENTFED " +
                       ",(SELECT NOMBRE FROM MU WHERE CDGEF = ORF.CDGEF AND CODIGO = ORF.CDGMU) MUNIC " +
                       ",(SELECT NOMBRE FROM LO WHERE CDGEF = ORF.CDGEF AND CDGMU = ORF.CDGMU AND CODIGO = ORF.CDGLO) LOC " +
                       ",(SELECT NOMBRE FROM COL WHERE CDGEF = ORF.CDGEF AND CDGMU = ORF.CDGMU AND CDGLO = ORF.CDGLO AND CODIGO = ORF.CDGCOL) COL " +
                       ",(SELECT CDGPOSTAL FROM COL WHERE CDGEF = ORF.CDGEF AND CDGMU = ORF.CDGMU AND CDGLO = ORF.CDGLO AND CODIGO = ORF.CDGCOL) CODPOSTAL " +
                       "FROM ORF " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + orgFond + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL ORIGEN DE LOS RECURSOS SELECCIONADO
    public string getInfoOrigenRec(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_ORIGEN_REC " +
                       "WHERE CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PASIVO
    public string getInfoPasivo(string clave, string alias, string fecha, string fechaFin, string moneda, string asesor)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strClave = string.Empty;
        string strAlias = string.Empty;
        string strFecha = string.Empty;
        string strMoneda = string.Empty;
        string strAsesor = string.Empty;

        if (clave != null && clave != "")
            strClave = "AND UPPER(SUP.CLAVE) LIKE '%" + clave + "%' ";

        if (alias != null && alias != "")
            strAlias = "AND UPPER(SUP.ALIAS) LIKE '%" + alias + "%' ";

        if (fecha != "")
            strFecha = "AND SUP.FECHA BETWEEN '" + fecha + "' AND '" + fechaFin + "' ";

        if (moneda != null && moneda != "")
            strMoneda = "AND PRC.CDGMO = '" + moneda + "' ";

        if (asesor != null && asesor != "")
            strAsesor = "AND PE.CODIGO = '" + asesor + "' ";

        string query = "SELECT PRC.CDGCLNS CODIGO " +
                       ",PRC.CICLO " +
                       ",PRC.CLNS " +
                       ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                       ",TO_CHAR(FNFECHASIGPAGO(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.PLAZO),'DD/MM/YYYY') FIN " +
                       ",PRC.CANTENTRE " +
                       ",PRC.TASA " +
                       ",ROUND((PRC.TASA * 12),2) TASAANUAL " +
                       ",(SELECT DESCRIPCION FROM TI WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGTI) TASAREF " +
                       ",PRC.MARGENAPL " +
                       ",ROUND(PRC.MARGENINT,2) MARGENINT " +
                       ",PRC.PLAZO " +
                       ",(SELECT NOMBRE FROM TCR WHERE CDGEM = PCR.CDGEM AND CODIGO = PCR.CDGTCR) TIPOCREDITO " +
                       ",'-' GARANTIA " +
                       ",PRC.CDGFID " +
                       ",PRC.CDGSUP " +
                       ",SUP.CLAVE " +
                       ",SUP.ALIAS " +
                       ",TO_CHAR(SUP.FECHA,'DD/MM/YYYY') FECSUP " +
                       ",DECODE(PRC.PERIODICIDAD,'S','SEMANAL','C','CATORCENAL','Q','QUINCENAL','M','MENSUAL') PERIODICIDADCAP " +
                       ",DECODE(PRC.PERIODICIDAD,'S','SEMANAL','C','CATORCENAL','Q','QUINCENAL','M','MENSUAL') PERIODICIDAD " +
                       ",TO_CHAR((SELECT MIN(FECHA_PAGO) FROM TBL_AMORT WHERE CDGEM = PRC.CDGEM AND CDGCLNS = PRC.CDGCLNS AND CICLO = PRC.CICLO AND CLNS = PRC.CLNS AND FECHA_PAGO > TRUNC(SYSDATE)),'DD/MM/YYYY') FPROXPAGO " +
                       ",NVL((SELECT CD.SDO_CAPITAL FROM TBL_CIERRE_DIA CD WHERE CD.CDGEM = PRC.CDGEM AND CD.CDGCLNS = PRC.CDGCLNS AND CD.CICLO = PRC.CICLO AND CD.CLNS = PRC.CLNS AND CD.FECHA_CALC = (SELECT MAX(A.FECHA_CALC) FROM TBL_CIERRE_DIA A WHERE A.CDGEM = PRC.CDGEM AND A.CDGCLNS = PRC.CDGCLNS AND A.CICLO = PRC.CICLO AND A.CLNS = PRC.CLNS)),PRC.CANTENTRE) SDO_CAPITAL " +
                       ",NVL((SELECT CD.SDO_INTERES FROM TBL_CIERRE_DIA CD WHERE CD.CDGEM = PRC.CDGEM AND CD.CDGCLNS = PRC.CDGCLNS AND CD.CICLO = PRC.CICLO AND CD.CLNS = PRC.CLNS AND CD.FECHA_CALC = (SELECT MAX(A.FECHA_CALC) FROM TBL_CIERRE_DIA A WHERE A.CDGEM = PRC.CDGEM AND A.CDGCLNS = PRC.CDGCLNS AND A.CICLO = PRC.CICLO AND A.CLNS = PRC.CLNS)),0) SDO_INTERES " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMACRED " +
                       ",NOMBREC(NULL, NULL, 'I', 'N', PE.NOMBRE1, PE.NOMBRE2, PE.PRIMAPE, PE.SEGAPE) NOMASESOR " +
                       ",(SELECT NOMBRE FROM MO WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGMO) DENOMINACION " +
                       ",CL.CONTACTO1 " +
                       ",CL.TELCON1 " +
                       ",CL.EMAILCON1 " +
                       ",CL.CONTACTO2 " +
                       ",CL.TELCON2 " +
                       ",CL.EMAILCON2 " +
                       "FROM PRC, SUPLEMENTO SUP, PE, CL, PCR " +
                       "WHERE PRC.CDGEM = '" + empresa + "' " +
                       "AND PRC.CDGOCPE NOT IN ('IDPR') " +         //CONDICION QUE EXCLUYE AL EJECUTIVO DE RECURSOS PROPIOS
                       strMoneda +
                       "AND PRC.NATURALEZA = 'P' " +
                       "AND SUP.CDGEM = PRC.CDGEM " +
                       "AND SUP.CDGFID = PRC.CDGFID " +
                       "AND SUP.CODIGO = PRC.CDGSUP " +
                       strClave +
                       strAlias +
                       strFecha +
                       "AND PE.CDGEM = PRC.CDGEM " +
                       "AND PE.CODIGO = PRC.CDGOCPE " +
                       strAsesor +
                       "AND CL.CDGEM = PRC.CDGEM " +
                       "AND CL.CODIGO = PRC.CDGCL " +
                       "AND PCR.CDGEM = PRC.CDGEM " +
                       "AND PCR.CDGTPC = PRC.CDGTPC " +
                       "AND PCR.CODIGO = PRC.CDGPCR " +
                       "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA PERSONA SELECCIONADA
    public string getInfoPersona(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT P.* " +
                       ",TO_CHAR(P.NACIMIENTO, 'DD/MM/YYYY') FECNAC " +
                       ",(SELECT PAI.NOMBRE FROM PAI WHERE PAI.CODIGO = P.CDGPAI) PAIS " +
                       ",(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = P.CDGEF) ENTFED " +
                       ",(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = P.CDGEF AND MU.CODIGO = P.CDGMU ) MUNIC " +
                       ",(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = P.CDGEF AND LO.CDGMU = P.CDGMU AND LO.CODIGO = P.CDGLO) LOC " +
                       ",(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = P.CDGEF AND COL.CDGMU = P.CDGMU AND COL.CDGLO = P.CDGLO AND COL.CODIGO = P.CDGCOL) COL " +
                       ",(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = P.CDGEF AND COL.CDGMU = P.CDGMU AND COL.CDGLO = P.CDGLO AND COL.CODIGO = P.CDGCOL) CDGPOSTAL " +
                       ",(SELECT PAI.NOMBRE FROM PAI WHERE PAI.CODIGO = P.CDGPAINEG) PAISNEG " +
                       ",(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = P.CDGEFNEG) ENTFEDNEG " +
                       ",(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = P.CDGEFNEG AND MU.CODIGO = P.CDGMUNEG) MUNICNEG " +
                       ",(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = P.CDGEFNEG AND LO.CDGMU = P.CDGMUNEG AND LO.CODIGO = P.CDGLONEG) LOCNEG " +
                       ",(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = P.CDGEFNEG AND COL.CDGMU = P.CDGMUNEG AND COL.CDGLO = P.CDGLONEG AND COL.CODIGO = P.CDGCOLNEG) COLNEG " +
                       ",(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = P.CDGEFNEG AND COL.CDGMU = P.CDGMUNEG AND COL.CDGLO = P.CDGLONEG AND COL.CODIGO = P.CDGCOLNEG) CDGPOSTALNEG " +
                       "FROM PERSONA P " +
                       "WHERE P.CDGEM = '" + empresa + "' " +
                       "AND P.CODIGO = '" + codigo + "'";
                       
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRODUCTO DE CREDITO SELECCIONADO
    public string getInfoProdCred(string tipoProd, string prod)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PCR.*, " +
                       "TO_CHAR(PCR.VALIDOHASTA, 'DD/MM/YYYY') VIGENCIA " +
                       "FROM PCR " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGTPC = '" + tipoProd + "' " +
                       "AND CODIGO = '" + prod + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA GERENCIA REGIONAL
    public string getInfoReg(string regional)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT RG.* " +
                       ",(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = RG.CDGEF) ENTFED " +
                       ",(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = RG.CDGEF AND MU.CODIGO = RG.CDGMU ) MUNIC " +
                       ",(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = RG.CDGEF AND LO.CDGMU = RG.CDGMU AND LO.CODIGO = RG.CDGLO) LOC " +
                       ",(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = RG.CDGEF AND COL.CDGMU = RG.CDGMU AND COL.CDGLO = RG.CDGLO AND COL.CODIGO = RG.CDGCOL) COL " +
                       "FROM RG " +
                       "WHERE RG.CDGEM = '" + empresa + "' " +
                       "AND RG.CODIGO = '" + regional + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS REPOSITORIOS DISPONIBLES POR ACREDITADO
    public string getInfoRepo(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO " +
                       ",REPO " +
                       "FROM CL_DOC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + codigo + "' " +
                       "GROUP BY CODIGO, REPO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL SECTOR ECONOMICO
    public string getInfoSector(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM SE " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL CHEQUE CONSECUTIVO SIGUIENTE
    public string getInfoSigCheque(string cuenta, string coord)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NVL(MAX(TO_NUMBER(NOCHEQUE)),0) + 1 CHQSIG " +
                       "FROM (SELECT PRC.NOCHEQUE " +
                             "FROM PRC " +
                             "WHERE PRC.CDGEM = '" + empresa + "' " +
                             "AND PRC.CDGCB = '" + cuenta + "' " +
                             "AND ASCII(SUBSTR(PRC.NOCHEQUE,1,1)) < 65 " +
                             "UNION " +
                             "SELECT PD.NOCHEQUE " +
                             "FROM PRC_DISPOSICION PD " +
                             "WHERE PD.CDGEM = '" + empresa + "' " +
                             "AND PD.CDGCB = '" + cuenta + "' " +
                             "AND ASCII(SUBSTR(PD.NOCHEQUE,1,1)) < 65 " +
                             "UNION " +
                             "SELECT NOCHEQUE " +
                             "FROM CHEQUE_CANCELADO " +
                             "WHERE CDGEM = '" + empresa + "' " +
                             "AND CDGCB = '" + cuenta + "' " +
                             "UNION " +
                             "SELECT NOCHEQUE " +
                             "FROM PAG_GAR_SIM " +
                             "WHERE CDGEM = '" + empresa + "' " +
                             "AND CDGCB = '" + cuenta + "' " +
                             "UNION " +
                             "SELECT NOCHEQUE " +
                             "FROM PAG_DEV_EXC " +
                             "WHERE CDGEM = '" + empresa + "' " +
                             "AND CDGCB = '" + cuenta + "')";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DE LA SUCURSAL BANCARIA
    public string getInfoSucBancaria(string instBanc, string sucBanc)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SB.* " +
                       ",(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = SB.CDGEF) ENTFED " +
                       ",(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = SB.CDGEF AND MU.CODIGO = SB.CDGMU ) MUNIC " +
                       ",(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = SB.CDGEF AND LO.CDGMU = SB.CDGMU AND LO.CODIGO = SB.CDGLO) LOC " +
                       ",(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = SB.CDGEF AND COL.CDGMU = SB.CDGMU AND COL.CDGLO = SB.CDGLO AND COL.CODIGO = SB.CDGCOL) COL " +
                       ",(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = SB.CDGEF AND COL.CDGMU = SB.CDGMU AND COL.CDGLO = SB.CDGLO AND COL.CODIGO = SB.CDGCOL) CODPOSTAL " +
                       "FROM SB " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGIB = '" + instBanc + "' " +
                       "AND CODIGO = '" + sucBanc + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO CONSECUTIVO QUE LE CORRESPONDE AL SUPLEMENTO DEL FIDEICOMISO
    public string getCodigoSuplemento(string fideicomiso)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LPAD(NVL(MAX(TO_NUMBER(CODIGO)),0) + 1, 4, '0') CDGSUP " +
                       "FROM SUPLEMENTO " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGFID = '" + fideicomiso + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL FIDEICOMISO SELECCIONADO
    public string getInfoSuplemento(string fideicomiso, string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SUP.* " +
                       ",TO_CHAR(FECHA,'DD/MM/YYYY') FECSUP " +
                       "FROM SUPLEMENTO SUP " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGFID = '" + fideicomiso + "' " +
                       "AND CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL FIDEICOMISO SELECCIONADO
    public string getInfoSuplementoCred(string fideicomiso, string suplemento)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SUP.* " +
                       ",TO_CHAR(SUP.FECHA,'DD/MM/YYYY') FECSUP " +
                       ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                       ",TO_CHAR(FNFECHASIGPAGO(PRC.CDGEM, PRC.CDGCLNS, PRC.CICLO, PRC.CLNS, PRC.PLAZO),'DD/MM/YYYY') FIN " +
                       ",PRC.CANTENTRE " +
                       ",TO_CHAR((SELECT MIN(FECHA_PAGO) FROM TBL_AMORT WHERE CDGEM = PRC.CDGEM AND CDGCLNS = PRC.CDGCLNS AND CICLO = PRC.CICLO AND CLNS = PRC.CLNS AND FECHA_PAGO > TRUNC(SYSDATE)),'DD/MM/YYYY') FPROXPAGO " +
                       ",NVL((SELECT CD.SDO_CAPITAL FROM TBL_CIERRE_DIA CD WHERE CD.CDGEM = PRC.CDGEM AND CD.CDGCLNS = PRC.CDGCLNS AND CD.CICLO = PRC.CICLO AND CD.CLNS = PRC.CLNS AND CD.FECHA_CALC = (SELECT MAX(A.FECHA_CALC) FROM TBL_CIERRE_DIA A WHERE A.CDGEM = PRC.CDGEM AND A.CDGCLNS = PRC.CDGCLNS AND A.CICLO = PRC.CICLO AND A.CLNS = PRC.CLNS)),PRC.CANTENTRE) SDO_CAPITAL " +
                       ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMACRED " +
                       ",CL.CONTACTO1 " +
                       ",CL.TELCON1 " +
                       ",CL.EMAILCON1 " +
                       ",CL.CONTACTO2 " +
                       ",CL.TELCON2 " +
                       ",CL.EMAILCON2 " +
                       "FROM SUPLEMENTO SUP, PRC, CL " +
                       "WHERE SUP.CDGEM = '" + empresa + "' " +
                       "AND SUP.CDGFID = '" + fideicomiso + "' " +
                       "AND SUP.CODIGO = '" + suplemento + "' " +
                       "AND PRC.CDGEM = SUP.CDGEM " +
                       "AND PRC.CDGFID = SUP.CDGFID " +
                       "AND PRC.CDGSUP = SUP.CODIGO " +
                       "AND CL.CDGEM = PRC.CDGEM " +
                       "AND CL.CODIGO = PRC.CDGCL " +
                       "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL TIPO DE PERSONA SELECCIONADO
    public string getInfoTipoPers(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_TIPO_PERSONA " +
                       "WHERE CODIGO = '" + codigo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS PERSONAS RELACIONADAS CON LA PERSONA
    public string getListaPersonasRelac(string persona, string tipo)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PP.CDGPERSREL CODIGO " +
                       ",(SELECT NOMBREC(NULL, NULL, 'I', 'N', P.NOMBRE1, P.NOMBRE2, P.PRIMAPE, P.SEGAPE) FROM PERSONA P WHERE P.CDGEM = PP.CDGEM AND P.CODIGO = PP.CDGPERSREL) NOMBRE " +
                       "FROM PERSONA_PERSREL PP " +
                       "WHERE PP.CDGEM = '" + empresa + "' " +
                       "AND PP.CDGPERSONA = '" + persona + "' " +
                       "AND PP.TIPO = '" + tipo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS PRODUCTOS DE CREDITO DISPONIBLES EN LA EMPRESA
    public string getProdCred(string tipoProd, string sucursal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string querySuc = string.Empty;

        if (sucursal != "" && sucursal != null)
            querySuc = "AND PCR.CDGFDI = (SELECT INDICE FROM CO WHERE CDGEM = PCR.CDGEM AND CODIGO = '" + sucursal + "')";

        string query = "SELECT PCR.*, " +
                       "TO_CHAR(PCR.VALIDOHASTA,'DD/MM/YYYY') FVALIDO " +
                       "FROM PCR " +
                       "WHERE PCR.CDGEM = '" + empresa + "' " +
                       "AND PCR.CDGTPC = '" + tipoProd + "' " +
                       querySuc;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA TABLA DE AMORTIZACION DE LA DISPOSICION
    public string getTablaAmortDisp(string orgFond, string lineaCred, string disp)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        int iRes;

        try
        {
            string query = "SELECT T.* " +
                           ",TO_CHAR(T.FPAGO,'DD/MM/YYYY') FECHA " +
                           ",ROUND(CAPITAL,2) CAP " +
                           ",ROUND(INTERES,2) INT " +
                           ",ROUND(CANTIDAD,2) TOTAL " +
                           "FROM TADISP T " +
                           "WHERE T.CDGEM = '" + empresa + "' " +
                           "AND T.CDGORF = '" + orgFond + "' " +
                           "AND T.CDGLC = '" + lineaCred + "' " +
                           "AND T.CDGDISP = '" + disp + "'";

            iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

            if (iRes == 1)
                xml = dref.GetXml();
            return xml;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            return "";
        }
    }
}
