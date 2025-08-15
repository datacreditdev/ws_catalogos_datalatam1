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
/// Descripción breve de InfoListado
/// </summary>
public class InfoListado
{
    Engine oE = new Engine();
    private string cdgEmpresa;

	public InfoListado()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //METODO QUE PERMITE EXTRAER LA INFORMACION DE LOS GRUPOS QUE TIENEN SU DESEMBOLSO PENDIENTE EN LA FECHA INDICADA
    public string getAcredDesChq(string usuario, string codigo, string aPaterno, string aMaterno, string fecha)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryPaterno = string.Empty;
        string queryMaterno = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND CL.CODIGO LIKE '" + codigo + "%' ";
        if (aPaterno != "")
            queryPaterno = "AND UPPER(CL.PRIMAPE) LIKE UPPER('" + aPaterno + "%') ";
        if (aMaterno != "")
            queryMaterno = "AND UPPER(CL.SEGAPE) LIKE UPPER('" + aMaterno + "%') ";

        string query = "SELECT PRC.CDGPRPE COD_AS, " +
                        "PRC.CDGCL, " +
                        "PRC.CICLO, " +
                        "PRC.CANTAUTOR, " +
                        "PRC.TASA, " +
                        "PRC.PLAZO, " +
                        "PRC.PERIODICIDAD, " +
                        "PRC.DIAJUNTA, " +
                        "PRC.PERIGRCAP, " +
                        "PRC.PERIGRINT, " +
                        "PRC.DESFASEPAGO, " +
                        "PRC.CDGTI, " +
                        "PRC.MODOAPLIRECA, " +
                        "PRC.INICIO, " +
                        "PRC.COMITE, " +
                        "PRC.SCOMITE, " +
                        "TO_CHAR(TRUNC(PRC.FCOMITE)) FCOMITE, " +
                        "NOMBREC (PRC.CDGEM, PRC.CDGCL, 'I', 'N', '','','','') NOMBRE_CL, " +
                        "CO.NOMBRE NOMBRE_CO, " +
                        "PRC.CDGCO, " +
                        "PRC.FORMAENTREGA, " +
                        "PRC.CDGMCI CDGMCI, " +
                        "SC.CDGDO " +
                        "FROM PRC, CO, SC, CL " +
                        "WHERE PRC.CDGEM = '" + empresa + "' " +
            //"AND NVL(PRN.REPORTE,' ') NOT LIKE '%C' " +
                        "AND PRC.NOCHEQUE IS NULL " +
                        "AND PRC.SITUACION = 'T' " +
                        "AND PRC.FORMAENTREGA IN ('I','G') " +
                        "AND PRC.INICIO = '" + fecha + "' " +
                        "AND PRC.CLNS IN ('I','G') " +
                        "AND SC.CDGEM = PRC.CDGEM " +
                        "AND SC.CDGCL = PRC.CDGCL " +
                        "AND SC.CICLO = PRC.CICLO " +
                        "AND SC.CLNS = PRC.CLNS " +
                        "AND CO.CDGEM = PRC.CDGEM " +
                        "AND CO.CODIGO = PRC.CDGCO " +
                        "AND CL.CDGEM = PRC.CDGEM " +
                        "AND CL.CODIGO = PRC.CDGCL " +
                        "AND PRC.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                        queryCodigo +
                        queryPaterno +
                        queryMaterno +
                        "ORDER BY PRC.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LOS ACREDITADOS QUE RECIBIERON SU DESEMBOLSO MEDIANTE ORDENES DE PAGO
    public string getAcredOrdenPago(string cuenta, string fecha)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT OP.NOMBRE_CL NOMBREC, " +
                "OP.CDGCL, " +
                "OP.REFERENCIA, " +
                "OP.CANTIDAD, " +
                "OP.CDGNS, " +
                "NS.NOMBRE GRUPO, " +
                "OP.CICLO, " +
                "OP.NOCHEQUE " +
                "FROM PRC, ORDEN_PAGO OP, PRN, NS, CL " +
                "WHERE PRN.CDGEM = '" + empresa + "' " +
                "AND PRN.INICIO = '" + fecha + "' " +
                "AND PRC.CDGEM = PRN.CDGEM " +
                "AND PRC.CDGNS = PRN.CDGNS " +
                "AND PRC.CICLO = PRN.CICLO " +
            //"AND PRC.SITUACION = 'E' " +
                "AND PRC.FEXPCHEQUE IS NOT NULL " +
                "AND OP.CDGEM = PRC.CDGEM " +
                "AND OP.CDGNS = PRC.CDGNS " +
                "AND OP.CDGCL = PRC.CDGCL " +
                "AND OP.FEXPCHEQUE = PRC.FEXPCHEQUE " +
                "AND OP.CDGCB = '" + cuenta + "' " +
                "AND OP.SITUACION = 'D' " +
            //"AND ASCII(UPPER(SUBSTR(PRC.NOCHEQUE,1,1))) >= 65 " +
                "AND NS.CDGEM = PRN.CDGEM " +
                "AND NS.CODIGO = PRN.CDGNS " +
                "AND CL.CDGEM = PRC.CDGEM " +
                "AND CL.CODIGO = PRC.CDGCL " +
                "ORDER BY REFERENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        int n = dref.Tables[0].Rows.Count;

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS GRUPOS SEGUN LA SUCURSAL
    public string getAcredUsuario(string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO ID, " +
                       "NOMBREC(CDGEM,CODIGO,'I','N',NULL,NULL,NULL,NULL) NOMBRE, " +
                       "CDGCO SUC, " +
                       "(CODIGO || ' ' || NOMBREC(CDGEM,CODIGO,'I','N',NULL,NULL,NULL,NULL)) DESCRIPCION " +
                       "FROM CL " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "ORDER BY NOMBRE1";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS GRUPOS SEGUN LA SUCURSAL
    public string getGrupos(string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO ID, " +
                       "NOMBRE, " +
                       "CDGCO SUC, " +
                       "(CODIGO || ' ' || NOMBRE) DESCRIPCION " +
                       "FROM NS " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION DE LOS GRUPOS QUE TIENEN SU DESEMBOLSO PENDIENTE EN LA FECHA INDICADA
    public string getGruposDesChq(string usuario, string codigo, string grupo, string fecha)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND NS.CODIGO LIKE '" + codigo + "%' ";
        if (grupo != "")
            queryGrupo = "AND UPPER(NS.NOMBRE) LIKE UPPER('" + grupo + "%') ";

        string query = "SELECT PRN.CDGPRPE COD_AS, " +
                        "PRN.CDGNS CDGNS, " +
                        "PRN.CICLO, " +
                        "PRN.TASA, " +
                        "PRN.PLAZO, " +
                        "PRN.PERIODICIDAD, " +
                        "PRN.DIAJUNTA, " +
                        "PRN.PERIGRCAP, " +
                        "PRN.PERIGRINT, " +
                        "PRN.DESFASEPAGO, " +
                        "PRN.CDGTI, " +
                        "PRN.MODOAPLIRECA, " +
                        "PRN.INICIO, " +
                        "PRN.COMITE, " +
                        "PRN.SCOMITE, " +
                        "TO_CHAR(TRUNC(PRN.FCOMITE)) FCOMITE, " +
                        "NOMBREC (PRN.CDGEM, PRN.CDGNS, 'G', 'N', '','','','') NOMBRE_NS, " +
                        "CO.NOMBRE NOMBRE_CO, " +
                        "PRN.CDGCO, " +
                        "PRN.FORMAENTREGA, " +
                        "PRN.CDGMCI AS CDGMCI, " +
                        "PRN.NOMBRECH, " +
                        "SN.CDGDO " +
                        "FROM PRN, CO, NS, SN " +
                        "WHERE PRN.CDGEM = '" + empresa + "' " +
                        //"AND NVL(PRN.REPORTE,' ') NOT LIKE '%C' " +
                        "AND (SELECT COUNT(CDGCL) FROM PRC WHERE CDGEM = PRN.CDGEM AND CDGNS = PRN.CDGNS AND CICLO = PRN.CICLO AND NOCHEQUE IS NULL) >= 1 " +
                        "AND PRN.SITUACION = 'T' " +
                        "AND PRN.NOMBRECH IS NULL " +
                        "AND PRN.FORMAENTREGA IN ('I','G') " +
                        "AND PRN.INICIO = '" + fecha + "' " +
                        "AND SN.CDGEM = PRN.CDGEM " +
                        "AND SN.CDGNS = PRN.CDGNS " +
                        "AND SN.CICLO = PRN.CICLO " +
                        "AND CO.CDGEM = PRN.CDGEM " +
                        "AND CO.CODIGO = PRN.CDGCO " +
                        "AND NS.CDGEM = PRN.CDGEM " +
                        "AND NS.CODIGO = PRN.CDGNS " +
                        "AND NS.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                        queryCodigo +
                        queryGrupo +
                        "ORDER BY PRN.CDGNS";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION DE LOS GRUPOS QUE TIENEN SU DESEMBOLSO PENDIENTE EN LA FECHA INDICADA
    public string getGruposDesESIA(string usuario, string codigo, string grupo, string fecha)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND NS.CODIGO LIKE '" + codigo + "%' ";
        if (grupo != "")
            queryGrupo = "AND UPPER(NS.NOMBRE) LIKE UPPER('" + grupo + "%') ";

        string query = "SELECT PRN.CDGPRPE COD_AS " +
                       ",PRN.CDGNS CDGNS, " +
                        "PRN.CICLO, " +  
                        "PRN.TASA, " +
                        "PRN.PLAZO, PRN.PERIODICIDAD, PRN.DIAJUNTA, PRN.PERIGRCAP, PRN.PERIGRINT, " +
                        "PRN.DESFASEPAGO, PRN.CDGTI, PRN.MODOAPLIRECA, " +
                        "PRN.INICIO, " +
                        "PRN.COMITE, " +
                        "PRN.SCOMITE, TO_CHAR(TRUNC(PRN.FCOMITE)) FCOMITE, " +
                        "NOMBREC (PRN.CDGEM, PRN.CDGNS, 'G', 'N', '','','','') NOMBRE_NS, " +
                        "CO.NOMBRE NOMBRE_CO, " +
                        "PRN.FORMAENTREGA, PRN.CDGMCI, " +
                        "PRN.NOMBRECH " +
                        "FROM PRN, CO, NS " +
                        "WHERE  PRN.CDGEM = '" + empresa + "' " +
                        "AND NVL(PRN.REPORTE,' ') NOT LIKE '%C' " +
                        "AND PRN.SITUACION='T' " +
                        "AND PRN.NOMBRECH IS NULL " +
                        "AND PRN.FORMAENTREGA IN('I','G') " +
                        "AND CO.CDGEM = PRN.CDGEM " +
                        "AND CO.CODIGO = PRN.CDGCO " +
                        "AND PRN.INICIO = '" + fecha + "' " +
                        "AND NS.CDGEM = PRN.CDGEM " +
                        "AND NS.CODIGO = PRN.CDGNS " +
                        "AND NS.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                        queryCodigo +
                        queryGrupo +
                        "ORDER BY PRN.CDGNS";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION DEL GRUPO SEGUN LOS CRITERIOS DE SELECCION
    public string getGrupos(string usuario, string codigo, string grupo)
    {
        DataSet dref = new DataSet();
        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND NS.CODIGO LIKE '" + codigo + "%' ";
        if (grupo != "")
            queryGrupo = "AND UPPER(NS.NOMBRE) LIKE UPPER('" + grupo + "%') ";

        string query = "SELECT NS.CODIGO, " +
                       "NS.NOMBRE GRUPO, " +
                       "CO.CODIGO CDGCO, " +
                       "CO.NOMBRE COORDINACION, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CODIGO = NS.CDGMU AND MU.CDGEF = NS.CDGEF) MUNIC, " +
                       "NS.CDGPRPE, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE PE.CDGEM = '" + empresa + "' AND CODIGO = NS.CDGPRPE) PROMOTOR, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CODIGO = NS.CDGLO AND LO.CDGEF = NS.CDGEF AND LO.CDGMU = NS.CDGMU) LOCALIDAD, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CODIGO = NS.CDGCOL AND COL.CDGEF = NS.CDGEF AND COL.CDGMU = NS.CDGMU AND COL.CDGLO = NS.CDGLO) COLONIA " +
                       "FROM NS, CO " +
                       "WHERE NS.CDGEM = '" + empresa + "' " +
                       "AND NS.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                       "AND CO.CODIGO = NS.CDGCO " +
                       "AND CO.CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryGrupo +
                       "ORDER BY NS.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION DEL GRUPO SEGUN LOS CRITERIOS DE SELECCION
    public string getGruposTipoProd(string usuario, string codigo, string grupo, string tipoProd)
    {
        DataSet dref = new DataSet();
        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string queryProd = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND NS.CODIGO LIKE '" + codigo + "%' ";
        if (grupo != "")
            queryGrupo = "AND UPPER(NS.NOMBRE) LIKE UPPER('" + grupo + "%') ";
        if (tipoProd != "")
            queryProd = "AND ((SELECT COUNT(*) FROM SN, TPC WHERE SN.CDGEM = NS.CDGEM AND SN.CDGNS = NS.CODIGO AND TPC.CDGEM = SN.CDGEM AND TPC.CODIGO = SN.CDGTPC AND TPC.CATEGORIA = '" + tipoProd + "') > 0 OR (SELECT COUNT(*) FROM PRN_LEGAL WHERE CDGEM = NS.CDGEM AND CDGCLNS = NS.CODIGO AND CLNS = 'G' AND TIPO = SUBSTR('" + tipoProd + "',1,1)) > 0 OR (SELECT COUNT(*) FROM SN WHERE CDGEM = NS.CDGEM AND CDGNS = NS.CODIGO) = 0) ";

        string query = "SELECT NS.CODIGO, " +
                       "NS.NOMBRE GRUPO, " +
                       "CO.CODIGO CDGCO, " +
                       "CO.NOMBRE COORDINACION, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CODIGO = NS.CDGMU AND MU.CDGEF = NS.CDGEF) MUNIC, " +
                       "NS.CDGPRPE, " +
                       "(SELECT NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE PE.CDGEM = '" + empresa + "' AND CODIGO = NS.CDGPRPE) PROMOTOR, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CODIGO = NS.CDGLO AND LO.CDGEF = NS.CDGEF AND LO.CDGMU = NS.CDGMU) LOCALIDAD, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CODIGO = NS.CDGCOL AND COL.CDGEF = NS.CDGEF AND COL.CDGMU = NS.CDGMU AND COL.CDGLO = NS.CDGLO) COLONIA " +
                       "FROM NS, CO " +
                       "WHERE NS.CDGEM = '" + empresa + "' " +
                       "AND NS.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                       "AND CO.CODIGO = NS.CDGCO " +
                       "AND CO.CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryGrupo +
                       queryProd +
                       "ORDER BY NS.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LA INFORMACION DE LA INSTITUCION BANCARIA QUE COINCIDE CON LOS CRITERIOS DE CONSULTA
    public string getListaInstBancaria(string codigo, string instBanc)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryCodigo = string.Empty;
        string queryInstBanc = string.Empty;

        if (codigo != "")
            queryCodigo = "AND CODIGO LIKE '" + codigo + "%' ";
        if (instBanc != "")
            instBanc = "AND UPPER(NOMBRE) LIKE UPPER('" + instBanc + "%') ";

        string query = "SELECT IB.* " +
                       "FROM IB " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryInstBanc +
                       "ORDER BY CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS ACREDITADOS QUE PERTENECEN AL GRUPO 
    public string getListaAcred(string grupo)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NS.CDGCO, CL.*, " +
                       "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL, " +
                       "TO_CHAR(CN.INICIO,'DD/MM/YYYY') INICIO, " +
                       "DECODE(CN.ESTATUS,'A','Activo','C','Cambio','B','Baja') ESTATUS, " +
                       "CASE WHEN SUBSTR(FNVALIDAPOLFR(CL.CDGEM, CL.CODIGO, 'G'),1,1) = '0' THEN " +
                            "1 " +
                       "ELSE " +
                            "0 " +
                       "END MARCAFR " +
                       "FROM CL,CN,NS " +
                       "WHERE CN.CDGEM = CL.CDGEM " +
                       "AND CN.CDGCL = CL.CODIGO " +
                       "AND CN.INICIO = (SELECT MAX(TRUNC(CN.INICIO)) FROM CN WHERE CN.CDGEM = '" + empresa + "' AND CN.CDGNS =  '" + grupo + "' AND CN.CDGCL = CL.CODIGO) " +
                       "AND CN.CDGEM =  '" + empresa + "' " +
                       "AND CN.CDGNS =  '" + grupo + "' " +
                       "AND NS.CDGEM = CN.CDGEM " +
                       "AND NS.CODIGO = CN.CDGNS " +
                        //"AND FIN IS NULL " +  
                       "AND CN.ESTATUS IN ('A','C','B') " +
                       "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '%' ) OR UPPER(CL.EMPRESA) LIKE ( '%' )) " +
                       "AND nvl(UPPER(CL.SEGAPE),' ') LIKE nvl(UPPER( '%' ),' ') " +
                       "AND UPPER(CL.CODIGO) LIKE UPPER( '%' ) " +
                       "ORDER BY CL.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS PRESENTES EN EL PRESTAMO QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcredPr(string tipoProd, string clnsRel, string cdgclnsRel, string cicloRel, string cdgclns, string clns)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryAcred = string.Empty;
        string xml = "";

        if (clnsRel == "G")
        {
            if (cdgclns != "" && clns == "G")
                queryAcred = "AND PRC.CDGCL NOT IN (SELECT CDGCL FROM CN WHERE CDGEM = PRC.CDGEM AND CDGNS = '" + cdgclns + "' AND FIN IS NULL AND ESTATUS = 'A') ";

            query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'A', NULL, NULL, NULL, NULL) NOMBREC, " +
                    "PRC.CGDCLNS, " +
                    "PRC.CDGCL, " +
                    "PRC.CICLO, " +
                    "PRC.CANTENTRE, " +
                    "PRC.CANTAUTOR, " +
                    "PRC.CDGCB, " +
                    "PRC.FEXP, " +
                    "PRC.NOCHEQUE, " +
                    "PRC.SITUACION, " +
                    "DECODE(PRC.SITUACION, 'A', 'Aut. Cartera', 'T', 'Aut. Tesorería', 'E', 'Entregado', 'D', 'Devuelto', 'L', 'Liquidado') SITUACIONC, " +
                    "TO_CHAR(PRC.SOLICITUD, 'DD/MM/YYYY') FECSOL, " +
                    "PRC.CDGEM, " +
                    "PRC.CLNS, " +
                    "PRC.DOMICILIA " +
                    "FROM PRN, PRC, CL " +
                    "WHERE PRN.CDGEM = '" + empresa + "' " +
                    "AND PRN.CDGTPC = '" + tipoProd + "' " +
                    "AND PRN.CDGNS = '" + cdgclnsRel + "' " +
                    "AND PRN.CICLO = '" + cicloRel + "' " +
                    "AND PRN.SITUACION = 'E' " +
                    "AND PRC.CDGEM = PRN.CDGEM " +
                    "AND PRC.CDGCLNS = PRN.CDGNS " +
                    "AND PRC.CLNS = '" + clnsRel + "' " +
                    "AND PRC.CICLO = PRN.CICLO " +
                    "AND PRC.SITUACION = 'E' " +
                    queryAcred +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "ORDER BY PRC.CDGCL";
        }
        else if (clns == "I")
        {
            query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'A', NULL, NULL, NULL, NULL) NOMBREC, " +
                    "PRC.CDGCLNS, " +
                    "PRC.CDGCL, " +
                    "PRC.CICLO, " +
                    "PRC.CANTENTRE, " +
                    "PRC.CANTAUTOR, " +
                    "PRC.CDGCB, " +
                    "PRC.FEXP, " +
                    "PRC.NOCHEQUE, " +
                    "PRC.SITUACION, " +
                    "DECODE(PRC.SITUACION, 'A', 'Aut. Cartera', 'T','Aut. Tesorería', 'E', 'Entregado', 'D', 'Devuelto', 'L', 'Liquidado') SITUACIONC, " +
                    "TO_CHAR(PRC.SOLICITUD, 'DD/MM/YYYY') FECSOL, " +
                    "PRC.CDGEM, " +
                    "PRC.CLNS, " +
                    "PRC.DOMICILIA " +
                    "FROM PRC, CL " +
                    "WHERE PRC.CDGEM = '" + empresa + "' " +
                    "AND PRC.CDGTPC = '" + tipoProd + "' " +
                    "AND PRC.CDGCLNS = '" + cdgclnsRel + "' " +
                    "AND PRC.CLNS = '" + clnsRel + "' " +
                    "AND PRC.CICLO = '" + cicloRel + "' " +
                    "AND PRC.SITUACION = 'E' " +
                    "AND CL.CDGEM = PRC.CDGEM " +
                    "AND CL.CODIGO = PRC.CDGCL " +
                    "ORDER BY PRC.CDGCL";
        }

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS PRESENTES EN EL PRESTAMO QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcredPrcChq(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I','A', NULL, NULL, NULL, NULL) NOMBREC, " +
                "PRC.CDGNS, " +
                "PRC.CDGCL, " +
                "PRC.CICLO, " +
                "PRC.CANTENTRE, " +
                "PRC.CANTAUTOR, " +
                "PRC.CDGCB, " +
                "PRC.FEXP, " +
                "PRC.NOCHEQUE, " +
                "PRC.SITUACION, " +
                "DECODE(PRC.SITUACION, 'A', 'Aut. Cartera', 'T', 'Aut. Tesorería', 'E', 'Entregado', 'D', 'Devuelto', 'L', 'Liquidado') SITUACIONC, " +
                "TO_CHAR(prc.solicitud,'DD/MM/YYYY') FECSOL, " +
                "PRC.CDGEM, " +
                "PRC.CLNS, " +
                "PRC.CDGCLNS, " +
                "PRC.DOMICILIA, " +
                "(SELECT COUNT(SITUACION) " +
                    "FROM PRC " +
                    "WHERE CDGEM = CL.CDGEM " +
                    "AND CDGCL = CL.CODIGO " +
                    "AND SITUACION IN ('E', 'S') " +
                    "AND (PRC.CDGNS, PRC.CICLO) NOT IN (SELECT  '" + grupo + "' , '" + ciclo + "' FROM DUAL)) TIENESALDO, " +
                "REFERENCIA(PRC.CDGEM, PRC.CDGCL, 'C', 0) CHEQUE " +
                "FROM PRC,CL " +
                "WHERE PRC.CDGEM = '" + empresa + "' " +
                "AND PRC.CDGNS =   '" + grupo + "' " +
                "AND PRC.CICLO =   '" + ciclo + "' " +
                "AND PRC.NOCHEQUE IS NULL " +
                "AND PRC.CDGEM = CL.CDGEM " +
                "AND PRC.CDGCL = CL.CODIGO " +
                "ORDER BY PRC.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE SOLICITIDES CORRESPONDIENTES A UN GRUPO
    public string getListaSolic(string grupo)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SN.*, " +
                       "TO_CHAR(SN.SOLICITUD,'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SN.INICIO,'DD/MM/YYYY') FECENTRE, " +
                       "DECODE(SN.SITUACION, 'A', 'Autorizado', 'D', 'Devolución total', 'R', 'Rechazado', 'S', 'Solicitado') NSOLICITUD, " +
                       "NVL(MULTPER,1) MULTPER2 " +
                       "FROM SN " +
                       "WHERE SN.CDGEM = '" + empresa + "' " +
                       "AND SN.CDGNS =  '" + grupo + "' " +
                       "AND SN.CICLO < '50'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS PRESENTES EN EL PRESTAMO QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcredPrn(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'A', NULL, NULL, NULL, NULL) NOMBREC, " +
                "PRC.CDGNS, " +
                "PRC.CDGCL, " +
                "PRC.CICLO, " +
                "PRC.CANTENTRE, " +
                "PRC.CANTAUTOR, " +
                "PRC.CDGCB, " +
                "PRC.FEXP, " +
                "PRC.NOCHEQUE, " +
                "PRC.SITUACION, " +
                "DECODE(PRC.SITUACION, 'A', 'Aut. Cartera', 'T','Aut. Tesorería', 'E', 'Entregado', 'D', 'Devuelto', 'L', 'Liquidado') SITUACIONC, " +
                "TO_CHAR(PRC.SOLICITUD,'DD/MM/YYYY') FECSOL, " +
                "PRC.CDGEM, " +
                "PRC.CLNS, " +
                "PRC.CDGCLNS, " +
                "PRC.DOMICILIA, " +
                "(SELECT COUNT(SITUACION) " +
                    "FROM PRC " +
                    "WHERE CDGEM = CL.CDGEM " +
                    "AND CDGCL = CL.CODIGO " +
                    "AND SITUACION IN ('E', 'S') " +
                    "AND (PRC.CDGNS,PRC.CICLO) NOT IN (SELECT  '" + grupo + "' , '" + ciclo + "'  FROM DUAL)) TIENESALDO, " +
                "REFERENCIA(PRC.CDGEM, PRC.CDGCL, 'C', 0) CHEQUE " +
                "FROM PRC,CL " +
                "WHERE PRC.CDGEM = '" + empresa + "' " +
                "AND PRC.CDGNS =   '" + grupo + "' " +
                "AND PRC.CICLO =   '" + ciclo + "' " +
                "AND PRC.CDGEM = CL.CDGEM " +
                "AND PRC.CDGCL = CL.CODIGO " +
                "ORDER BY PRC.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS PRESENTES EN LA SOLICITUD QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcredSolic(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT SC.*, " +
                "TO_CHAR(SC.SOLICITUD,'DD/MM/YYYY') FECSOL, " +
                "(CASE WHEN SC.SITUACION = 'A' OR SC.SITUACION = 'R' THEN SC.SITUACION " +
                      "WHEN SC.SITUACION = 'S' THEN (CASE WHEN (SELECT COUNT(*) FROM CL_MARCA WHERE CDGEM = SC.CDGEM AND CDGCL = SC.CDGCL AND CDGCLNS = SC.CDGNS AND CLNS = SC.CLNS AND CICLO = SC.CICLO AND TIPOMARCA = 'BA') > 0 THEN " +
                                                       "'B' " +
                                                   "ELSE 'S' END) " +
                "END) SITACRED, " +
                "(CASE WHEN SC.SITUACION = 'A' THEN 'Autorizado' " +
                     "WHEN SC.SITUACION = 'R' THEN 'Rechazado' " +
                     "WHEN SC.SITUACION = 'S' THEN (CASE WHEN (SELECT COUNT(*) FROM CL_MARCA WHERE CDGEM = SC.CDGEM AND CDGCL = SC.CDGCL AND CDGCLNS = SC.CDGNS AND CLNS = SC.CLNS AND CICLO = SC.CICLO AND TIPOMARCA = 'BA') > 0 THEN " +
                                                       "'No Renueva' " +
                                                   "ELSE 'Solicitado' END) " +
                "END) SITUACIONC, " +
                "PI.PROYECTO, " +
                "PI.NOMBRE, " +
                "DECODE(PI.TIPO,'A','Avio','R','Refaccionario','P','Reest. pasivos',' ') TIPOC, " +
                "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A',NULL,NULL,NULL,NULL) NOMBRE_CL, " +
                "PI.NOMBRE CDGPIC, " +
                "(SELECT CDGRECH FROM SC_RECHAZO SCR WHERE SCR.CDGEM = SC.CDGEM AND SCR.CDGCLNS = SC.CDGNS AND SCR.CLNS = SC.CLNS AND SCR.CICLO = SC.CICLO AND SCR.CDGCL = SC.CDGCL) RECHAZO, " +
                "SC.AVAL, " +
                "(SELECT NOMBREC(CDGEM, CODIGO,'I','N',NULL,NULL,NULL,NULL) FROM CL WHERE CDGEM = SC.CDGEM AND CODIGO = SC.AVAL) NOMAVAL " +
                "FROM SC,CL,PI " +
                "WHERE SC.CDGEM =  '" + empresa + "' " +
                "AND SC.CDGNS =  '" + grupo + "' " +
                "AND SC.CICLO = '" + ciclo + "' " +
                "AND SC.CDGEM = PI.CDGEM(+) " +
                "AND SC.CDGCL = PI.CDGCL(+) " +
                "AND SC.CDGPI = PI.PROYECTO(+) " +
                "AND SC.CDGEM = CL.CDGEM " +
                "AND SC.CDGCL = CL.CODIGO " +
                "ORDER BY CL.PRIMAPE,CL.SEGAPE,CL.NOMBRE1, CL.NOMBRE2";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS ACREDITANTES DEL SUPLEMENTO
    public string getListaAcredSup(string fideicomiso, string suplemento)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SA.* " +
                       "FROM SUPLEMENTO_ACREDITANTE SA " +
                       "WHERE SA.CDGEM = '" + empresa + "' " +
                       "AND SA.CDGFID = '" + fideicomiso + "' " +
                       "AND SA.CDGSUP = '" + suplemento  + "' " +
                       "AND SA.BAJA IS NULL " +
                       "ORDER BY SA.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS QUE SE INCORPORARAN A LA SOLICITUD
    public string getListaAcredNvaSolic(string grupo, string fecSolic)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CODIGO CDGCL " +
                ",NOMBREC(CL.CDGEM,CL.CODIGO,'I','A',NULL,NULL,NULL,NULL) NOMBRE_CL " +
                "FROM CL, CN " +
                "WHERE CN.CDGEM = '" + empresa + "' " +
                "AND CN.CDGNS = '" + grupo + "' " +
                "AND CL.CDGEM = CN.CDGEM " +
                "AND CL.CODIGO = CN.CDGCL " +
                "AND CN.ESTATUS = 'A' " +
                "AND CN.INICIO <= TO_DATE('" + fecSolic + "','DD/MM/YYYY') " +
                "AND CN.FIN IS NULL " +
                "AND CL.BAJA IS NULL " +
                "ORDER BY CL.PRIMAPE,CL.SEGAPE,CL.NOMBRE1, CL.NOMBRE2";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE ACTIVIDADES ECONOMICAS
    public string getListaActEco(string sector, string giro)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT * " +
                "FROM AE " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGSE = '" + sector + "' " +
                "AND CDGGI = '" + giro + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE ARTEFACTOS DISPONIBLES PARA ESTABLECER LA PRELACION DE MOVIMIENTOS
    public string getListaArtefacto(string codigo, string artefacto)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT * " +
                "FROM AR " +
                "WHERE UPPER(CODIGO) LIKE UPPER( '" + codigo + "%' ) " +
                "AND UPPER(DESCRIPCION) LIKE UPPER( '" + artefacto + "%' ) " +
                "ORDER BY DESCRIPCION";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS SUPLEMENTOS QUE COINCIDEN CON LOS CRITERIOS
    public string getListaBusqSup(string fideicomiso, string suplemento)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryFid = string.Empty;
        string querySup = string.Empty;

        if (fideicomiso != "")
            queryFid = "AND FID.NUMERO LIKE UPPER('" + fideicomiso + "%') ";
        if (suplemento != "")
            querySup = "AND SUP.CLAVE LIKE UPPER('" + suplemento + "%') ";

        string query = "SELECT SUP.CODIGO " + 
                       ",SUP.CLAVE " +
                       ",SUP.CDGFID " +
                       ",FID.NUMERO NUMFID " +
                       "FROM SUPLEMENTO SUP, FIDEICOMISO FID " +
                       "WHERE SUP.CDGEM = '" + empresa + "' " +
                       "AND FID.CDGEM = SUP.CDGEM " +
                       "AND FID.CODIGO = SUP.CDGFID " +
                       queryFid +
                       querySup +
                       "ORDER BY SUP.CLAVE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS LINEAS DE CREDITO REGISTRADAS DE CIERTA ORGANIZACION FONDEADORA
    public string getListaCausaBajaAcred()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO " +
                       ",DESCRIPCION " +
                       ",SALDADEUDA " +
                       "FROM MS " +
                       "ORDER BY DESCRIPCION";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE CHEQUERAS QUE PERTENECEN A LA CUENTA Y LA COORDINACION
    public string getListaChequera(string cuenta, string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CH.*, " +
                "TO_CHAR(CH.FALTA, 'DD/MM/YYYY') FECALTA, " +
                "CO.NOMBRE COORD, " +
                "(SELECT NOMBRE FROM IB WHERE CDGEM = CB.CDGEM AND CODIGO = CB.CDGIB) BANCO " +
                "FROM CHEQUERA CH, CO, CB " +
                "WHERE CH.CDGEM = '" + empresa + "' " +
                "AND CH.CDGCB = '" + cuenta + "' " +
                "AND CH.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = CH.CDGEM) " +
                "AND CO.CDGEM = CH.CDGEM " +
                "AND CO.CODIGO = CH.CDGCO " +
                "AND CB.CDGEM = CH.CDGEM " +
                "AND CB.CODIGO = CH.CDGCB " +
                "ORDER BY CH.CODIGO, CH.CDGCO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE CICLOS CORRESPONDIENTES AL PRODUCTO DE CREDITO SELECCIONADO
    public string getListaCiclo(string tipoProd, string prod)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT * " +
                "FROM CI " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGTPC = '" + tipoProd + "' " +
                "AND CDGPCR = '" + prod + "' " +
                "ORDER BY CICLO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE CICLOS CORRESPONDIENTES AL PRODUCTO DE CREDITO SELECCIONADO
    public string getListaComProd(string tipoProd, string prod)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT TMP.* " +
                ",TM.NOMBRE NOMMOV " +
                ",DECODE(TMP.OPCIONAL,'P','Opcional','B','Obligatorio') OPCDESC " +
                ",TC.DESCRIPCION TCDESC " +
                "FROM TMP, TM, CAT_TIPO_CARGO TC " +
                "WHERE TMP.CDGEM = '" + empresa + "' " +
                "AND TMP.CDGTPC = '" + tipoProd + "' " +
                "AND TMP.CDGPCR = '" + prod + "' " +
                "AND TM.CODIGO = TMP.CDGTM " +
                "AND TC.CODIGO = TMP.TIPOCARGO " +
                "ORDER BY TMP.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE REGISTROS DE PAGO CORRESPONDIENTES AL CICLO DEL GRUPO
    public string getListaControlPagos(string grupo, string ciclo, string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CST.CDGNS " +
                ",NS.NOMBRE NOMNS " +
                ",CST.CICLO " +
                ",CST.PAGOREAL CANTIDAD " +
                ",CST.SECUENCIA " +
                ",TO_CHAR(CST.FREALPAGO,'DD/MM/YYYY') FECPAGO " +
                ",TO_CHAR(CST.FREGISTRO,'DD/MM/YYYY') FECREG " +
                ",DECODE(CST.TIPO,'S','SEMANAL','P','EXTEMPORANEO') TIPOREG " +
                "FROM CONTROL_PAGOS CST, NS " +
                "WHERE CST.CDGEM = '" + empresa + "' " +
                "AND CST.CDGNS = '" + grupo + "' " +
                "AND CST.CICLO = '" + ciclo + "' " +
                "AND NS.CDGEM = CST.CDGEM " +
                "AND NS.CODIGO = CST.CDGNS " +
                "ORDER BY FREALPAGO, SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE COORDINACIONES QUE PERTENECEN A UNA DETERMINADA REGION
    public string getListaCoordESIA(string regional)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CO.*, " +
                "NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE_CL " +
                "FROM CO,PE " +
                "WHERE CO.CDGEM =  '" + empresa + "' " +
                "AND CO.CDGRG =  '" + regional + "' " +
                "AND PE.CDGEM(+)  = CO.CDGEM " +
                "AND PE.CODIGO(+) = CO.CDGPE " +
                "ORDER BY CO.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE REGISTROS DE CUENTAS BANCARIAS QUE CORRESPONDEN A LOS CRITERIOS DE CONSULTA
    public string getListaCuentaBancaria(string instBanc, string sucBanc)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CB.* " +
                ",DECODE(ACTIVO,'S','ACTIVA','N','INACTIVA') ACTIVA " +
                ",DECODE(TIPOCTA,'1','CUENTA GENERAL','2','CUENTA DEL SUPLEMENTO','3','SUBCUENTA') TIPOCUENTA " +
                ",DECODE(TIPO,'P','DISPERSORA','D','RECEPTORA','A','AMBAS') TIPOMOV " +
                "FROM CB " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGIB = '" + instBanc + "' " +
                "AND CDGSB = '" + sucBanc + "' " +
                "ORDER BY CODIGO, NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS CUENTAS DEL SUPLEMENTO
    public string getListaCuentaSup(string fideicomiso, string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CB.* " +
                       ",IB.NOMBRE BANCO " +
                       "FROM SUPLEMENTO_CUENTA SC, CB, IB " +
                       "WHERE SC.CDGEM = '" + empresa + "' " +
                       "AND SC.CDGFID = '" + fideicomiso + "' " +
                       "AND SC.CDGSUP = '" + codigo + "' " +
                       "AND CB.CDGEM = SC.CDGEM " +
                       "AND CB.CODIGO = SC.CDGCB " +
                       "AND IB.CDGEM = CB.CDGEM " +
                       "AND IB.CODIGO = CB.CDGIB";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL DELEGADO FIDUCIARIO DEL FIDEICOMISO
    public string getListaDelegadoFid(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT FD.* " +
                       "FROM FIDEICOMISO_DELEGADO FD " +
                       "WHERE FD.CDGEM = '" + empresa + "' " +
                       "AND FD.CDGFID = '" + codigo + "' " +
                       "AND FD.BAJA IS NULL " +
                       "ORDER BY FD.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE DISPOSICIONES DE LA LINEA DE CREDITO SELECCIONADA
    public string getListaDisposicion(string orgFond, string lineaCred)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT D.* " +
                ",TO_CHAR(D.FDISPOSICION, 'DD/MM/YYYY') FDISP " +
                "FROM DISPOSICION D " +
                "WHERE D.CDGEM = '" + empresa + "' " +
                "AND D.CDGORF = '" + orgFond + "' " +
                "AND D.CDGLC = '" + lineaCred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE DOCUMENTOS RELACIONADOS CON EL SUPLEMENTO
    public string getListaDocsSup(string fideicomiso, string suplemento)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CD.REPO " +
                       ",CD.ARCHIVO " +
                       ",CD.FORMATO " +
                       "FROM SUPLEMENTO SUP, PRC, CL_DOC CD " +
                       "WHERE SUP.CDGEM = '" + empresa + "' " +
                       "AND SUP.CDGFID = '" + fideicomiso + "' " +
                       "AND SUP.CODIGO = '" + suplemento + "' " +
                       "AND PRC.CDGEM = SUP.CDGEM " +
                       "AND PRC.CDGFID = SUP.CDGFID " +
                       "AND PRC.CDGSUP = SUP.CODIGO " +
                       "AND CD.CDGEM = PRC.CDGEM " +
                       "AND CD.REPO = PRC.CDGCL || PRC.CICLO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE EXCECPCIONES ASIGANADAS A CADA ACREDITADO
    public string getListaExcepcionAcred(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM PRC_EXCEPCION " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE EXCECPCIONES ASIGANADAS AL GRUPO
    public string getListaExcepcionGrupo(string grupo, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM PRN_EXCEPCION " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGNS = '" + grupo + "' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS FIDEICOMISOS
    public string getListaFideicomiso(string codigo, string fideicomiso)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryCodigo = string.Empty;
        string queryFid = string.Empty;

        if (codigo != "")
            queryCodigo = "AND CODIGO LIKE '" + codigo + "%' ";
        if (fideicomiso != "")
            queryFid = "AND UPPER(NUMERO) LIKE UPPER('" + fideicomiso + "%') ";

        string query = "SELECT FID.* " +
                       ",TO_CHAR(FECHA, 'DD/MM/YYYY') FECFID " +
                       "FROM FIDEICOMISO FID " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryFid +
                       "AND BAJA IS NULL"; 

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS REGISTROS DE AQUELLOS CLIENTES QUE CUMPLEN CON LOS FILTROS Y PUEDEN MARCARSE PARA UN FONDEO
    public string getListaFondeo(string usuario)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string xml = "";
        int iRes;

        string query = "SELECT F.* " +
                       ",ROUND(F.SDO_CAPITAL,2) SALDO " +
                       ",(SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) FROM CL WHERE CL.CDGEM = F.CDGEM AND CL.CODIGO = F.CDGCL) NOMCL " +
                       ",DECODE(F.REGISTRO,'V','true','F','false') REG " +
                       ",DECODE(F.REGISTRO,'V','true','F','false') REGANT " +
                       ",TO_CHAR(PRN.INICIO,'DD/MM/YYYY') FINICIO " +
                       "FROM FONDEO F, PRN " +
                       "WHERE F.CDGEM = '" + empresa + "' " +
                       "AND F.CDGPE = '" + usuario + "' " +
                       "AND PRN.CDGEM = F.CDGEM " +
                       "AND PRN.CDGNS = F.CDGNS " +
                       "AND PRN.CICLO = F.CICLO " +
                       "ORDER BY PRN.INICIO, PRN.CDGNS";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (dref.Tables[0].Rows.Count > 0)
        {
            DataRow dtot = dref.Tables[0].NewRow();
            dtot["SALDO"] = Convert.ToDecimal(dref.Tables[0].Compute("Sum(SALDO)", ""));
            dref.Tables[0].Rows.Add(dtot);
        }
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS LINEAS DE CREDITO REGISTRADAS DE CIERTA ORGANIZACION FONDEADORA
    public string getListaGiro(string sector)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM GI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGSE = '" + sector + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS GRUPOS QUE SERAN ENTREGADOS EN EL PROCESO MASIVO
    public string getListaGruposEntPrn(string fecha)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT PRN.*, " +
                "TO_CHAR(PRN.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                "DECODE(NVL(PRN.periodicidad,''), " +
                             "'S', 'Semanal', " +
                             "'Q', 'Quincenal', " +
                             "'C', 'Catorcenal', " +
                             "'M', 'Mensual') PERITRAN, " +
                "NS.NOMBRE NOMNS " +
                "FROM PRN, NS " +
                "WHERE PRN.CDGEM = '" + empresa + "' " +
                "AND PRN.INICIO = '" + fecha + "' " +
                "AND PRN.SITUACION = 'T' " +
                "AND PRN.CDGCB IS NOT NULL " +
                "AND NS.CDGEM = PRN.CDGEM " +
                "AND NS.CODIGO = PRN.CDGNS";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS GRUPOS QUE SERAN ENTREGADOS EN EL PROCESO MASIVO
    public string getListaInstCred(string inst, string descInst)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT TI.CODIGO " +
                       ",TI.DESCRIPCION " +
                       ",NVL(VTI.TASA,0) TASA " +
                       ",TI.TIPO " +
                       ",DECODE(TI.TIPO,'R','RECARGO','C','CRÉDITO','A','AHORRO','F','FONDEO') DESCTIPO " +
                       "FROM TI, VTI " +
                       "WHERE TI.CDGEM = VTI.CDGEM(+) " +
                       "AND TI.CODIGO = VTI.CDGTI(+) " +
                       "AND VTI.VALHASTA IS NULL " +
                       "AND TI.CDGEM = '" + empresa + "' " +
                       "AND TI.CODIGO LIKE '" + inst + "%' " +
                       "AND TI.DESCRIPCION LIKE '" + descInst + "%'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS LINEAS DE CREDITO REGISTRADAS DE CIERTA ORGANIZACION FONDEADORA
    public string getListaLineaCred(string orgFond)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LC.* " +
                       ",TO_CHAR(LC.OTORGADA,'DD/MM/YYYY') FENTREGA " +
                       "FROM LC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGORF = '" + orgFond + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS MOVIMIENTOS DE GARANTIA REALIZADOS PARA EL GRUPO INDICADO
    public string getListaMovsGarantia(string cdgclns, string clns)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT ROWNUM NUMERO, A.* FROM (SELECT TO_CHAR(PGS.FPAGO, 'DD/MM/YYYY') FECHA, " +
                "PGS.REFERENCIA, " +
                "PGS.CANTIDAD, " +
                "PGS.CDGCB, " +
                "(CMG.DESCRIPCION || (SELECT CASE WHEN FDEPOSITO IS NOT NULL THEN " +
                                             "'(DEPOSITO REALIZADO EL ' || TO_CHAR(FDEPOSITO,'DD/MM/YYYY') || ')' " +
                                             "ELSE '' " +
                                             "END " +
                                     "FROM PDI " +
                                     "WHERE CDGEM = PGS.CDGEM " +
                                     "AND CDGCLNS = PGS.CDGCLNS " +
                                     "AND CLNS = PGS.CLNS " +
                                     "AND SECUENCIAIM = PGS.SECPAGO " +
                                     "AND CDGCB = PGS.CDGCB " +
                                     "AND CANTIDAD = PGS.CANTIDAD " +
                                     "AND FECHAIM = PGS.FPAGO)) DESCRIPCION " +
                "FROM PAG_GAR_SIM PGS, CAT_MOVS_GAR CMG " +
                "WHERE PGS.CDGEM = '" + empresa + "' " +
                "AND PGS.CDGCLNS = '" + cdgclns + "' " +
                "AND PGS.CLNS = '" + clns + "' " +
                "AND PGS.ESTATUS <> 'CA' " +
                "AND CMG.CODIGO = PGS.ESTATUS " +
                "ORDER BY PGS.FPAGO) A " +
                "ORDER BY NUMERO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS MIEMBROS DEL COMITE DE MONITOREO DEL FIDEICOMISO
    public string getListaMiembroCMFid(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT FM.* " +
                       "FROM FIDEICOMISO_MIEMCM FM " +
                       "WHERE FM.CDGEM = '" + empresa + "' " +
                       "AND FM.CDGFID = '" + codigo + "' " +
                       "AND FM.BAJA IS NULL " +
                       "ORDER BY FM.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS MIEMBROS DEL COMITE TECNICO DEL FIDEICOMISO
    public string getListaMiembroCTFid(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT FM.* " +
                       "FROM FIDEICOMISO_MIEMCT FM " +
                       "WHERE FM.CDGEM = '" + empresa + "' " +
                       "AND FM.CDGFID = '" + codigo + "' " +
                       "AND FM.BAJA IS NULL " +
                       "ORDER BY FM.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS MOVIMIENTOS DE DEVOLUCION DE EXCEDENTE REALIZADOS PARA EL GRUPO O ACREDITADO INDICADO
    public string getListaMovsDevExc(string cdgclns, string clns)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT ROWNUM NUMERO, A.* " +
                "FROM (SELECT PDE.* " +
                      ",TO_CHAR(PDE.FPAGO, 'DD/MM/YYYY') FECHA " +
                      ",CDE.NOMBRE DESCRIPCION " +
                      "FROM PAG_DEV_EXC PDE, CAT_DEV_EXCEDENTE CDE " +
                      "WHERE PDE.CDGEM = '" + empresa + "' " +
                      "AND PDE.CDGCLNS = '" + cdgclns + "' " +
                      "AND PDE.CLNS = '" + clns + "' " +
                      "AND PDE.ESTATUS <> 'CA' " +
                      "AND CDE.CODIGO = PDE.ESTATUS " +
                      "ORDER BY PDE.FPAGO, PDE.SECMOV) A " +
                "ORDER BY NUMERO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LOS NIVELES DE RIESGO CALCULADOS AL ACREDITADO 
    public string getListaNivelRiesgoAcred(string cdgcl)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NR.* " +
                       ",TO_CHAR(NR.FREGISTRO,'DD/MM/YYYY') FECREG " +
                       "FROM NIVEL_RIESGO NR " +
                       "WHERE NR.CDGEM = '" + empresa + "' " +
                       "AND NR.CDGCL = '" + cdgcl + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS ORGANIZACIONES FONDEADORAS REGISTRADAS
    public string getListaOrgFond(string codigo, string orgFond)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryCodigo = string.Empty;
        string queryOrgFond = string.Empty;

        if (codigo != "")
            queryCodigo = "AND CODIGO LIKE '" + codigo + "%' ";
        if (orgFond != "")
            queryOrgFond = "AND UPPER(NOMBREC(NULL,NULL,NULL,'N',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE)) LIKE UPPER('" + orgFond + "%') ";

        string query = "SELECT ORF.* " +
                       ",NOMBREC(NULL,NULL,NULL,'N',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE " +
                       ",TO_CHAR(ALTA, 'DD/MM/YYYY') FALTA " +
                       "FROM ORF " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryOrgFond;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS ORGANOS DE GOBIERNO
    public string getListaOrgGob(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TO_CHAR(OG.FECNAC,'DD/MM/YYYY') FECNAC " +
                       ",OG.* " +
                       ",DECODE(OG.TIPOCOM, 'CT', 'Comité Técnico', 'CM', 'Comité de Monitoreo') NOMTIPOCOM " +
                       "FROM CL_ORGGOB OG " +
                       "WHERE OG.CDGEM = '" + empresa + "' " +
                       "AND OG.CDGCL = '" + codigo + "' " +
                       "AND OG.BAJA IS NULL " +
                       "ORDER BY OG.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LAS PARTES DEL FIDEICOMISO
    public string getListaPartFideicomiso(string codigo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT FP.* " +
                       ",FF.NOMBRE NOMFIG " +
                       "FROM FIDEICOMISO_PARTE FP, CAT_FIGURA_FIDEICOMISO FF " +
                       "WHERE FP.CDGEM = '" + empresa + "' " +
                       "AND FP.CDGFID = '" + codigo + "' " +
                       "AND FP.BAJA IS NULL " +
                       "AND FF.CODIGO = FP.CDGFIG " +
                       "ORDER BY FP.SECUENCIA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION LOS REGISTROS DE PERSONA QUE COINCIDEN CON LOS CRITERIOS DE BUSQUEDA
    public string getListaPersona(string usuario, string codigo, string aPaterno, string aMaterno)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryPaterno = string.Empty;
        string queryMaterno = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND P.CODIGO LIKE '" + codigo + "%' ";
        if (aPaterno != "")
            queryPaterno = "AND UPPER(P.PRIMAPE) LIKE UPPER('" + aPaterno + "%') ";
        if (aMaterno != "")
            queryMaterno = "AND UPPER(P.SEGAPE) LIKE UPPER('" + aMaterno + "%') ";

        string query = "SELECT P.* " +
                        ",P.NOMBRE1 || ' ' || P.NOMBRE2 NOMBRES " +
                        "FROM PERSONA P " +
                        "WHERE P.CDGEM = '" + empresa + "' " +
                        queryCodigo +
                        queryPaterno +
                        queryMaterno +
                        "ORDER BY P.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS ARTEFACTOS QUE INTEGRAN EL PRODUCTO DE CREDITO
    public string getListaPrelacion(string tipoProd, string prodCred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PR.* " +
                       ",AR.DESCRIPCION ARTDESC " +
                       "FROM PRELACION PR, AR " +
                       "WHERE PR.CDGEM = '" + empresa + "' " +
                       "AND PR.CDGTPC = '" + tipoProd + "' " +
                       "AND PR.CDGPCR = '" + prodCred + "' " +
                       "AND AR.CODIGO = PR.CDGAR " +
                       "ORDER BY PR.ORDEN";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE PRESTAMOS CORRESPONDIENTES A UN ACREDITADO
    [WebMethod]
    public string getListaPrnDispInd(string acred)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRC.CICLO " +
                       ",PRC.CANTAUTOR " +
                       ",PRC.CANTENTRE " +
                       ",PRC.TASA " +
                       ",DECODE(PRC.SITUACION,'A','Aut. Cartera','T','Aut. Tesorería','E','Entregado', 'D','Devuelto','L','Liquidado') SITUACION " +
                       ",TO_CHAR(PRC.SOLICITUD,'DD/MM/YYYY') FSOLICITUD " +
                       ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                       ",DECODE(PRC.CONCILIADO,'C','Si') CONCILIADO " +
                       ",TO_CHAR(PRC.AUTORCRR,'DD/MM/YYYY') FAUTORCRR " +
                       ",PRC.SECUENCIA " +
                       "FROM PRC_DISPOSICION PRC " +
                       "WHERE PRC.CDGEM =  '" + empresa + "' " +
                       "AND PRC.CDGCL =  '" + acred + "' " +
                       "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }


    //EXTRAE LA LISTA DE PRESTAMOS CORRESPONDIENTES A UN GRUPO
    public string getListaPrn(string grupo)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRN.CICLO, " +
                       "PRN.CANTAUTOR, " +
                       "PRN.CANTENTRE, " +
                       "PRN.TASA, " +
                       "DECODE(PRN.SITUACION,'A','Aut. Cartera','T','Aut. Tesorería','E','Entregado', 'D','Devuelto','L','Liquidado') SITUACION, " +
                       "TO_CHAR(PRN.INICIO,'DD/MM/YYYY') INICIO, " +
                       "DECODE(PRN.CONCILIADO,'C','Si') CONCILIADO, " +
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
                            "AND ESTATUS <> 'E' ) SUMADEV " +
                       "FROM PRN " +
                       "WHERE PRN.CDGEM =  '" + empresa + "' " +
                       "AND PRN.CDGNS =  '" + grupo + "' " +
                       "ORDER BY PRN.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE PRESTAMOS CORRESPONDIENTES A UN ACREDITADO
    public string getListaPrnInd(string acred)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRC.CICLO " +
                       ",PRC.CANTAUTOR " +
                       ",PRC.CANTENTRE " +
                       ",PRC.TASA " +
                       ",DECODE(PRC.SITUACION,'A','Aut. Cartera','T','Aut. Tesorería','E','Entregado', 'D','Devuelto','L','Liquidado') SITUACION " +
                       ",TO_CHAR(PRC.SOLICITUD,'DD/MM/YYYY') FSOLICITUD " +
                       ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                       ",DECODE(PRC.CONCILIADO,'C','Si') CONCILIADO " +
                       "FROM PRC " +
                       "WHERE PRC.CDGEM =  '" + empresa + "' " +
                       "AND PRC.CDGCL =  '" + acred + "' " +
                       "AND PRC.CLNS = 'I' " +
                       "ORDER BY PRC.INICIO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LOS PRODUCTOS DE CREDITO QUE CORRESPONDEN AL TIPO DE PRODUCTO SELECCIONADO
    public string getListaProdCred(string tipoProd)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PCR.*, " +
                       "MO.NOMBRE MONEDA, " +
                       "DECODE(NVL(PCR.PERIODICIDAD,''), " +
                             "'S', 'SEMANAL', " +
                             "'Q', 'QUINCENAL', " +
                             "'C', 'CATORCENAL', " +
                             "'M', 'MENSUAL') AS PERIO, " +
                       "TO_CHAR(PCR.VALIDOHASTA, 'DD/MM/YYYY') VIGENCIA " +
                       "FROM PCR, MO " +
                       "WHERE PCR.CDGEM = '" + empresa + "' " +
                       "AND MO.CDGEM(+) = PCR.CDGEM " +
                       "AND MO.CODIGO(+) = PCR.CDGMO " +
                       "AND PCR.CDGTPC = '" + tipoProd + "' " +
                       "ORDER BY PCR.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS SECTORES REGISTRADAS
    public string getListaSector(string codigo, string nombre)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryCodigo = string.Empty;
        string queryNombre = string.Empty;

        if (codigo != "")
            queryCodigo = "AND CODIGO LIKE '" + codigo + "%' ";
        if (nombre != "")
            queryNombre = "AND NOMBRE LIKE UPPER('" + nombre + "%') ";

        string query = "SELECT * " +
                       "FROM SE " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       queryCodigo +
                       queryNombre;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE SOLICITIDES CORRESPONDIENTES A UN ACREDITADO
    public string getListaSolicAcredInd(string acred)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SC.*, " +
                       "TO_CHAR(SC.SOLICITUD,'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SC.INICIO,'DD/MM/YYYY') FECENTRE, " +
                       "DECODE(SC.SITUACION,'A','Autorizado','D','Devolución  total','R','Rechazado','S','Solicitado') NSOLICITUD, " +
                       "NVL(MULTPER,1) MULTPER2 " +
                       "FROM SC " +
                       "WHERE SC.CDGEM = '" + empresa + "' " +
                       "AND SC.CDGCL =  '" + acred + "' " +
                       "AND SC.CLNS = 'I' " +
                       "AND SC.CICLO < '50'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE REGISTROS DE SUCURSALES BANCARIAS QUE CORRESPONDEN A LOS CRITERIOS DE CONSULTA
    public string getListaSucBancaria(string instBanc)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT SB.* " +
                ",DECODE(LABORSAB,'S','SI','N','NO') LABSAB " +
                "FROM SB " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGIB = '" + instBanc + "' " +
                "ORDER BY CODIGO, NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS SUPLEMENTOS DE FIDEICOMISO
    public string getListaSuplemento(string codFid)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        
        string query = "SELECT SUP.* " +
                       ",TO_CHAR(SUP.FECHA,'DD/MM/YYYY') FECSUP " +
                       "FROM SUPLEMENTO SUP " +
                       "WHERE SUP.CDGEM = '" + empresa + "' " +
                       "AND SUP.CDGFID = '" + codFid + "' " +
                       "AND SUP.BAJA IS NULL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getListaSuplemento(string clave, string alias, string fecha, string fechaFin)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryClave = string.Empty;
        string queryAlias = string.Empty;
        string queryFecha = string.Empty;

        if (clave != "")
            queryClave = "AND SUP.CLAVE LIKE '%" + clave + "%' ";
        if (alias != "")
            queryAlias = "AND SUP.ALIAS LIKE UPPER('%" + alias + "%') ";
        if (fecha != "")
            queryFecha = "AND SUP.FECHA BETWEEN '" + fecha + "' AND '" + fechaFin + "' ";

        string query = "SELECT SUP.* " +
                       ",TO_CHAR(SUP.FECHA, 'DD/MM/YYYY') FECSUP " +
                       "FROM SUPLEMENTO SUP, PRC " +
                       "WHERE SUP.CDGEM = '" + empresa + "' " +
                       queryClave +
                       queryAlias +
                       queryFecha +
                       "AND PRC.CDGEM = SUP.CDGEM " +
                       "AND PRC.CDGFID = SUP.CDGFID " +
                       "AND PRC.CDGSUP = SUP.CODIGO " +
                       "AND PRC.CDGOCPE NOT IN ('IDPR') " +
                       "AND PRC.NATURALEZA = 'A' " +
                       "ORDER BY SUP.FECHA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS MOVIMIENTOS DE LA TABLA DE AMORTIZACION
    public string getListaTablaAmort(string cdgclns, string ciclo, string clns)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TA.CDGCLNS " +
                       ",TA.CLNS " +
                       ",TA.CICLO " +
                       ",TRUNC(TA.CANTIDAD,2) CANTIDAD " +
                       ",TA.NOPAGO " +
                       ",TRUNC(TA.CAPITAL,2) CAPITAL " +
                       ",TRUNC(TA.INTERES,2) INTERES " +
                       ",TO_CHAR(TA.FECHA_PAGO,'DD/MM/YYYY') FECHA " +
                       ",(SELECT ABREV FROM MO WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGMO) MONEDA " +
                       ",CASE WHEN (SELECT MAX(FECHA_CALC) FROM TBL_CIERRE_DIA WHERE CDGEM = PRC.CDGEM AND CDGCLNS = PRC.CDGCLNS AND CICLO = PRC.CICLO AND CLNS = PRC.CLNS) >= TA.FECHA_PAGO THEN " +
                       "'PAGADO' " +
                       "ELSE " +
                       "'PENDIENTE' " +
                       "END ESTATUS " +
                       "FROM TBL_AMORT TA, PRC " +
                       "WHERE TA.CDGEM = '" + empresa + "' " +
                       "AND TA.CDGCLNS = '" + cdgclns + "' " +
                       "AND TA.CICLO = '" + ciclo + "' " +
                       "AND TA.CLNS = '" + clns + "' " +
                       "AND PRC.CDGEM = TA.CDGEM " +
                       "AND PRC.CDGCLNS = TA.CDGCLNS " +
                       "AND PRC.CICLO = TA.CICLO " +
                       "AND PRC.CLNS = TA.CLNS " +
                       "ORDER BY TA.FECHA_PAGO";

        /*string query = "SELECT TA.* " +
                       ",TO_CHAR(TA.FECHA_PAGO,'DD/MM/YYYY') FECHA " +
                       ",(SELECT ABREV FROM MO WHERE CDGEM = PRC.CDGEM AND CODIGO = PRC.CDGMO) MONEDA " +
                       ",'EN PROCESO' ESTATUS " +
                       "FROM TBL_AMORT TA, PRC " +
                       "WHERE TA.CDGEM = '" + empresa + "' " +
                       "AND TA.CDGCLNS = '" + cdgclns + "' " +
                       "AND TA.CICLO = '" + ciclo + "' " +
                       "AND TA.CLNS = '" + clns + "' " +
                       "AND PRC.CDGEM = TA.CDGEM " +
                       "AND PRC.CDGCLNS = TA.CDGCLNS " +
                       "AND PRC.CICLO = TA.CICLO " +
                       "AND PRC.CLNS = TA.CLNS " +
                       "ORDER BY TA.FECHA_PAGO";*/

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS MOVIMIENTOS DE LA TABLA DE AMORTIZACION
    public string getListaTablaAmortDisp(string cdgclns, string ciclo, string clns)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TA.* " +
                       ",TO_CHAR(TA.FECHA_PAGO) FECHA " +
                       "FROM TBL_AMORT TA " +
                       "WHERE TA.CDGEM = '" + empresa + "' " +
                       "AND TA.CDGCLNS = '" + cdgclns + "' " +
                       "AND TA.CICLO = '" + ciclo + "' " +
                       "AND TA.CLNS = '" + clns + "' " +
                       "ORDER BY TA.FECHA_PAGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE TASAS CORRESPONDIENTE A UN INSTRUMENTO DE CREDITO
    public string getListaTasaInst(string instrumento)
    {
        DataSet dref = new DataSet();

        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT VTI.CDGTI, " +
                       "VTI.TASA, " +
                       "TO_CHAR(VALDESDE, 'DD/MM/YYYY') FVALDESDE, " +
                       "TO_CHAR(VALHASTA, 'DD/MM/YYYY') FVALHASTA, " +
                       "VTI.USOCONT, " +
                       "VTI.USOPR, " +
                       "DECODE(USOPR, 'N', 'NO', 'S', 'SI') DESCUSOPR " +
                       "FROM VTI " +
                       "WHERE VTI.CDGEM = '" + empresa + "' " +
                       "AND VTI.CDGTI =  '" + instrumento + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE TASAS DISPONIBLES SEGUN EL USUARIO SELECCIONADO
    public string getListaTasaUsuario(string usuario)
    {
        DataSet dref = new DataSet();

        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PCR.CDGTPC " +
                       ",PCR.CODIGO CDGPCR " +
                       ",PCR.NOMBRE " +
                       ",PCR.TASA " +
                       "FROM PCR, PCRCO A " +
                       "WHERE PCR.CDGEM = '" + empresa + "' " +
                       "AND PCR.CDGTPC = '01' " +
                       "AND PCR.CDGFDI = '01' " +
                       "AND PCR.CODIGO NOT IN ('019') " +
                       "AND A.CDGEM = PCR.CDGEM " +
                       "AND A.CDGTPC = PCR.CDGTPC " +
                       "AND A.CDGPCR = PCR.CODIGO " +
                       "AND A.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGEM = A.CDGEM AND CDGPE = '" + usuario + "') " +
                       "GROUP BY PCR.CDGTPC " +
                       ",PCR.CODIGO " +
                       ",PCR.NOMBRE " +
                       ",PCR.TASA " +
                       "ORDER BY TASA ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE TIPOS DE MOVIMIENTOS DE COMISION
    public string getListaTipoMovComision(string codigo, string tipoMov)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT * " +
                "FROM TM " +
                "WHERE COMISIONES = 'S' " +
                "AND UPPER(CODIGO) LIKE UPPER( '" + codigo + "%' ) " +
                "AND UPPER(NOMBRE) LIKE UPPER( '" + tipoMov + "%' ) " +
                "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE PERMITE EXTRAER LA INFORMACION LOS REGISTROS DE PERSONA QUE COINCIDEN CON LOS CRITERIOS DE BUSQUEDA
    public string getPersona(string codigo, string nombre)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string queryNombre = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (codigo != "")
            queryCodigo = "AND P.CODIGO LIKE '" + codigo + "%' ";
        if (nombre != "")
            queryNombre = "AND UPPER(NOMBREC(NULL, NULL,'I','N',P.NOMBRE1,P.NOMBRE2,P.PRIMAPE,P.SEGAPE)) LIKE UPPER('" + nombre + "%') ";

        string query = "SELECT P.CODIGO " +
                        ",NOMBREC(NULL, NULL, 'I', 'N', P.NOMBRE1, P.NOMBRE2, P.PRIMAPE, P.SEGAPE) NOMBRE " +
                        "FROM PERSONA P " +
                        "WHERE P.CDGEM = '" + empresa + "' " +
                        queryCodigo +
                        queryNombre +
                        "ORDER BY P.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LAS REGIONES QUE COINCIDEN CON LOS PARAMETROS DE CONSULTA
    public string getRegionalESIA(string codigo, string regional)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT RG.*, " +
                       "NOMBREC(NULL,NULL,NULL,'A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMBRE_CL " +
                       "FROM RG, PE " +
                       "WHERE RG.CDGEM = '" + empresa + "' " +
                       "AND UPPER(RG.CODIGO) LIKE UPPER( '" + codigo + "%' ) AND UPPER(RG.NOMBRE) LIKE UPPER( '" + regional + "%' ) " +
                       "AND PE.CDGEM(+)  = RG.CDGEM " +
                       "AND PE.CODIGO(+) = RG.CDGPE " +
                       "ORDER BY RG.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
