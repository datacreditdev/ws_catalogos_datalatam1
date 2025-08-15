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
public class InfoAcreditado
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    private string cdgEmpresa;

	public InfoAcreditado()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS QUE CUMPLAN CON LOS CRITERIOS
    public string getAcred(string grupo, string codigo, string acred)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        if (grupo != "")
        {
            query = "SELECT NS.CDGCO, " +
                    "CL.*, " +
                    "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL, " +
                    "TO_CHAR(CN.INICIO,'DD/MM/YYYY') INICIO, " +
                    "DECODE(CN.ESTATUS,'A','Activo','C','Cambio','B','Baja') ESTATUS " +
                    "FROM CL,CN, NS " +
                    "WHERE CN.CDGEM = CL.CDGEM " +
                    "AND CN.CDGCL = CL.CODIGO " +
                    "AND CN.CDGEM =  '" + empresa + "' " +
                    "AND CN.CDGNS =  '" + grupo + "' " +
                    "AND NS.CDGEM = CN.CDGEM " +
                    "AND NS.CODIGO = CN.CDGNS " +
                    "AND FIN IS NULL " +
                    "AND CN.ESTATUS IN ('A','C','B') " +
                    "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + acred + "%' ) OR UPPER(CL.EMPRESA) LIKE ( '" + acred + "%' )) " +
                    "AND nvl(UPPER(CL.SEGAPE),' ') LIKE nvl(UPPER( '%' ),' ') " +
                    "AND UPPER(CL.CODIGO) LIKE UPPER( '" + codigo + "%' )";
        }
        else
        {
            query = "SELECT CL.CODIGO, " +
                    "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL " +
                    "FROM CL " +
                    "WHERE CL.CDGEM = '" + empresa + "' " +
                    "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + acred + "%' ) OR UPPER(CL.EMPRESA) LIKE ( '" + acred + "%' )) " +
                    "AND nvl(UPPER(CL.SEGAPE),' ') LIKE nvl(UPPER( '%' ),' ') " +
                    "AND UPPER(CL.CODIGO) LIKE UPPER( '" + codigo + "%' )";
        }
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getAcredDesChqDisp(string codigo, string aPaterno, string aMaterno, string fecha, string usuario)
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
                        "PRC.CDGMCI, " +
                        "SC.CDGDO, " +
                        "TO_CHAR(PRC.AUTORCRR,'DD/MM/YYYY') FAUTORCRR, " +
                        "PRC.SECUENCIA " +
                        "FROM PRC_DISPOSICION PRC, CO, SC_DISPOSICION SC, CL " +
                        "WHERE PRC.CDGEM = '" + empresa + "' " +
            //"AND NVL(PRN.REPORTE,' ') NOT LIKE '%C' " +
                        "AND PRC.NOCHEQUE IS NULL " +
                        "AND PRC.SITUACION = 'T' " +
                        "AND PRC.FORMAENTREGA IN ('I','G') " +
                        "AND PRC.INICIO = '" + fecha + "' " +
                        "AND PRC.CLNS = 'I' " +
                        "AND SC.CDGEM = PRC.CDGEM " +
                        "AND SC.CDGCL = PRC.CDGCL " +
                        "AND SC.CICLO = PRC.CICLO " +
                        "AND SC.CLNS = PRC.CLNS " +
                        "AND SC.SECUENCIA = PRC.SECUENCIA " +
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

    public string getAcredDispersion(string codigo, string nombre, string aPaterno, string fecha, string usuario)
    {
        DataSet dref = new DataSet();

        string queryFecha = string.Empty;
        string queryCodigo = string.Empty;
        string queryNombre = string.Empty;
        string queryPaterno = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        if (fecha != "")
            queryFecha = "AND PRC.INICIO = '" + fecha + "' ";
        if (codigo != "")
            queryCodigo = "AND CL.CODIGO LIKE '" + codigo + "%' ";
        if (nombre != "")
            queryNombre = "AND UPPER(CL.NOMBRE1) LIKE UPPER('" + nombre + "%') ";
        if (aPaterno != "")
            queryPaterno = "AND UPPER(CL.PRIMAPE) LIKE UPPER('" + aPaterno + "%') ";

        string query = "SELECT PRC.CDGPRPE COD_AS " +
                        ",PRC.CDGCL " +
                        ",PRC.CICLO " +
                        ",PRC.CANTAUTOR " +
                        ",PRC.TASA " +
                        ",PRC.PLAZO " +
                        ",PRC.PERIODICIDAD " +
                        ",TO_CHAR(PRC.INICIO,'DD/MM/YYYY') INICIO " +
                        ",NOMBREC(PRC.CDGEM, PRC.CDGCL, 'I', 'N', '','','','') NOMBRE_CL " +
                        ",PRC.CDGCO " +
                        ",PRC.FORMAENTREGA " +
                        "FROM PRC, CO, CL " +
                        "WHERE PRC.CDGEM = '" + empresa + "' " +
                        "AND PRC.SITUACION = 'T' " +
                        "AND PRC.FORMAENTREGA IN ('T') " +
                        queryFecha +
                        "AND PRC.CLNS = 'I' " +
                        "AND CO.CDGEM = PRC.CDGEM " +
                        "AND CO.CODIGO = PRC.CDGCO " +
                        "AND CL.CDGEM = PRC.CDGEM " +
                        "AND CL.CODIGO = PRC.CDGCL " +
                        "AND (SELECT COUNT(*) FROM CL_DISPERSION WHERE CDGEM = PRC.CDGEM AND CDGCLNS = PRC.CDGCLNS AND CICLO = PRC.CICLO AND CDGCL = PRC.CDGCL AND CLNS = PRC.CLNS) = 0 " +
                        "AND PRC.CDGCO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "') " +
                        queryCodigo +
                        queryNombre +
                        queryPaterno +
                        "ORDER BY PRC.CDGCL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LOS ACREDITADOS QUE COINCIDEN CON LOS CRITERIOS DE BUSQUEDA DE LISTA NEGRA
    public string getAcredListaNegra(string acred, string curp)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryAcred = string.Empty;
        string queryCurp = string.Empty;
        string xml = "";

        if (acred != null && acred != "")
            queryAcred = "AND CM.CDGCL LIKE '" + acred + "%' ";
        if (curp != null && curp != "")
            queryCurp = "AND CM.CURP LIKE UPPER('" + curp + "%') ";

        query = "SELECT CM.CDGCL " +
                ",CM.CURP " +
                ",CM.TIPOMARCA " +
                ",CM.ESTATUS " +
                ",CM.ALTAPE " +
                ",CM.ALTA " +
                ",CM.BAJAPE " +
                ",CM.BAJA " +
                ",CM.FREGISTRO " +
                ",CM.CAUSA " +
                ",CM.CAUSABAJA " +
                ",NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N',NULL,NULL,NULL,NULL) NOMBRE " +
                ",CLN.DESCRIPCION DESCCAUSA " +
                ",DECODE(CN.CDGNS,NULL,'Individual','Grupo') TIPOPREST " +
                ",CASE WHEN CN.CDGNS IS NOT NULL THEN " +
                    "NS.CDGCO " +
                "ELSE " +
                    "CL.CDGCO " +
                "END COORD " +
                ",CASE WHEN CN.CDGNS IS NOT NULL THEN " +
                    "(SELECT NOMBRE " +
                    "FROM CO " +
                    "WHERE CDGEM = NS.CDGEM " +
                    "AND CODIGO = NS.CDGCO) " +
                "ELSE " +
                    "(SELECT NOMBRE " +
                    "FROM CO " +
                    "WHERE CDGEM = CL.CDGEM " +
                    "AND CODIGO = CL.CDGCO) " +
                "END NOMCO " +
                ",CN.CDGNS " +
                ",NS.NOMBRE GRUPO " +
                "FROM CL_MARCA CM LEFT JOIN CL ON CM.CDGEM = CL.CDGEM AND CM.CDGCL = CL.CODIGO " +
                "LEFT JOIN CN ON CM.CDGEM = CN.CDGEM AND CM.CDGCL = CN.CDGCL AND CN.ESTATUS = 'A' AND CN.FIN IS NULL " +
                "LEFT JOIN NS ON CN.CDGEM = NS.CDGEM AND CN.CDGNS = NS.CODIGO " +
                ",CAT_CAUSA_LISTA_NEGRA CLN " +
                "WHERE CM.CDGEM = '" + empresa + "' " +
                queryAcred +
                queryCurp +
                "AND CM.TIPOMARCA = 'LN' " +
                "AND CM.ESTATUS = 'A' " +
                "AND CLN.CDGEM = CM.CDGEM " +
                "AND CLN.CODIGO = CM.CAUSA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE INFORMACION DEL CREDITO REVOLVENTE DEL ACREDITADO
    public string getCredRevolvente(string acred)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string xml = "";

        string query = "SELECT CDGEM " +
                       ",CDGCL " +
                       ",TO_CHAR(AUTORIZADO,'DD/MM/YYYY') AUTORIZADO " +
                       ",TO_CHAR(INICIO) INICIO " +
                       ",TO_CHAR(FIN) FIN " +
                       ",MONTO " +
                       ",AUTORIZAPE " +
                       ",TO_CHAR(FINPRC) FINPRC " +
                       "FROM CRR " +
                       "WHERE CDGEM =  '" + empresa + "' " +
                       "AND CDGCL =  '" + acred + "' " +
                       "ORDER BY AUTORIZADO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getCURP(string aPaterno, string aMaterno, string nombres, string fecha, string sexo, string nac)
    {
        formatoCURP g = new formatoCURP();
        string curp = g.genera_curp(aPaterno, aMaterno, nombres, fecha, sexo, nac);
        return curp;
    }

    //METODO QUE EXTRAE LA DIRECCION QUE TIENE REGISTRADO EL ACREDITADO
    public string getDirAcred(string acred)
    {
        int iRes = 0;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        string query = "SELECT CL.CALLE, " +
                       "CL.CDGEF, " +
                       "CL.CDGMU, " +
                       "CL.CDGLO, " +
                       "CL.CDGCOL, " +
                       "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = CL.CDGEF) ENTFED, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = CL.CDGEF AND MU.CODIGO = CL.CDGMU ) MUNIC, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = CL.CDGEF AND LO.CDGMU = CL.CDGMU AND LO.CODIGO = CL.CDGLO) LOC, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = CL.CDGEF AND COL.CDGMU = CL.CDGMU AND COL.CDGLO = CL.CDGLO AND COL.CODIGO = CL.CDGCOL) COL, " +
                       "(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = CL.CDGEF AND COL.CDGMU = CL.CDGMU AND COL.CDGLO = CL.CDGLO AND COL.CODIGO = CL.CDGCOL) CDGPOSTAL " +
                       "FROM CL " +
                       "WHERE CL.CDGEM = '" + empresa + "' " +
                       "AND CL.CODIGO = '" + acred + "'";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL ACREDITADO
    public string getInfoAcred(string acred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CL.CODIGO, " +
                       "CL.TIPOPERS, " +
                       "CL.CDGCO, " +
                       "NOMBREC(CL.CDGEM, CL.CODIGO, 'I', 'N', NULL, NULL, NULL, NULL) NOMCOMP, " +
                       "CL.NOMBRE1, " +
                       "CL.NOMBRE2, " +
                       "CL.PRIMAPE, " +
                       "CL.SEGAPE, " +
                       "CL.REPLEGAL, " +
                       "CL.SEXO, " +
                       "CL.CURP, " +
                       "CL.RFC, " +
                       "CL.IFE, " +
                       "TO_CHAR(CL.NACIMIENTO, 'DD/MM/YYYY') NACIMIENTO, " +
                       "CL.NACIONALIDAD, " +
                       "CL.NACIOPAI, " +
                       "CL.NACIOEF, " +
                       "CL.CALLE, " +
                       "CL.NOINT, " +
                       "CL.NOEXT, " + 
                       "CL.TELEFONO, " +
                       "CL.ENTRECALLES, " +
                       "CL.CDGPAI, " +
                       "CL.CDGEF, " +
                       "CL.CDGMU, " +
                       "CL.CDGLO, " +
                       "CL.CDGCOL, " +
                       "(SELECT UPPER(PAI.NOMBRE) FROM PAI WHERE PAI.CODIGO = CL.CDGPAI) PAIS, " +
                       "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = CL.CDGEF) ENTFED, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = CL.CDGEF AND MU.CODIGO = CL.CDGMU ) MUNIC, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = CL.CDGEF AND LO.CDGMU = CL.CDGMU AND LO.CODIGO = CL.CDGLO) LOC, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = CL.CDGEF AND COL.CDGMU = CL.CDGMU AND COL.CDGLO = CL.CDGLO AND COL.CODIGO = CL.CDGCOL) COL, " +
                       "(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = CL.CDGEF AND COL.CDGMU = CL.CDGMU AND COL.CDGLO = CL.CDGLO AND COL.CODIGO = CL.CDGCOL) CDGPOSTAL, " +
                       "CL.CALLENEG, " +
                       "CL.NOINTNEG, " +
                       "CL.NOEXTNEG, " +
                       "CL.TELEFONONEG, " +
                       "CL.ENTRECALLESNEG, " +
                       "CL.CDGPAINEG, " +
                       "CL.CDGEFNEG, " +
                       "CL.CDGMUNEG, " +
                       "CL.CDGLONEG, " +
                       "CL.CDGCOLNEG, " +
                       "(SELECT UPPER(PAI.NOMBRE) FROM PAI WHERE PAI.CODIGO = CL.CDGPAINEG) PAISNEG, " +
                       "(SELECT EF.NOMBRE FROM EF WHERE EF.CODIGO = CL.CDGEFNEG) ENTFEDNEG, " +
                       "(SELECT MU.NOMBRE FROM MU WHERE MU.CDGEF = CL.CDGEFNEG AND MU.CODIGO = CL.CDGMUNEG) MUNICNEG, " +
                       "(SELECT LO.NOMBRE FROM LO WHERE LO.CDGEF = CL.CDGEFNEG AND LO.CDGMU = CL.CDGMUNEG AND LO.CODIGO = CL.CDGLONEG) LOCNEG, " +
                       "(SELECT COL.NOMBRE FROM COL WHERE COL.CDGEF = CL.CDGEFNEG AND COL.CDGMU = CL.CDGMUNEG AND COL.CDGLO = CL.CDGLONEG AND COL.CODIGO = CL.CDGCOLNEG) COLNEG, " +
                       "(SELECT COL.CDGPOSTAL FROM COL WHERE COL.CDGEF = CL.CDGEFNEG AND COL.CDGMU = CL.CDGMUNEG AND COL.CDGLO = CL.CDGLONEG AND COL.CODIGO = CL.CDGCOLNEG) CDGPOSTALNEG, " +
                       "CL.EDOCIVIL, " +
                       "CL.NIVESCOLAR, " +
                       "CL.NODEPEND, " +
                       "(SELECT CASE WHEN COUNT(*) > 0 THEN " +
                           "1 " +
                        "ELSE " +
                           "0 END " +
                        "FROM CL_MARCA " +
                        "WHERE CDGEM = CL.CDGEM " +
                        "AND CDGCL = CL.CODIGO " +
                        "AND TIPOMARCA = 'LN' " +
                        "AND ESTATUS = 'A') MARCA, " +
                        "(SELECT CASE WHEN COUNT(*) > 0 THEN " +
                           "1 " +
                        "ELSE " +
                           "0 END " +
                        "FROM CL_MARCA " +
                        "WHERE CDGEM = CL.CDGEM " +
                        "AND CDGCL = CL.CODIGO " +
                        "AND TIPOMARCA = 'EN' " +
                        "AND ESTATUS = 'A') ENANO, " +
                        "(SELECT MONTOMAX " +
                        "FROM CL_MARCA " +
                        "WHERE CDGEM = CL.CDGEM " +
                        "AND CDGCL = CL.CODIGO " +
                        "AND TIPOMARCA = 'EN' " +
                        "AND ESTATUS = 'A') CANTENANO, " +
                        "CDGOCPE, " +
                        "(SELECT NOMBREC(NULL,NULL,'I','A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE CDGEM = CL.CDGEM AND CODIGO = CL.CDGOCPE) PROMOTOR, " +
                        "CDGPRPE, " +
                        "(SELECT NOMBREC(NULL,NULL,'I','A',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) FROM PE WHERE CDGEM = CL.CDGEM AND CODIGO = CL.CDGPRPE) RECUPERADOR, " +
                        /*"(SELECT R.RIESGO " +
                         "FROM NIVEL_RIESGO NR, CAT_RIESGO R " +
                         "WHERE NR.CDGEM = CL.CDGEM " +
                         "AND NR.CDGCL = CL.CODIGO " +
                         "AND NR.FREGISTRO = (SELECT MAX(FREGISTRO) " +
                                              "FROM NIVEL_RIESGO " +
                                              "WHERE CDGEM = CL.CDGEM " +
                                              "AND CDGCL = CL.CODIGO) " +
                        "AND R.CODIGO = NR.CDGRIESGO) NIVELRIESGO, " +*/
                        "CL.GIRO, " +
                        "CL.CDGORIREC, " +
                        "CL.CDGDESREC, " +
                        "CL.OTRODESREC, " +
                        "CL.PEP, " +
                        "CL.FIGURA, " +
                        "CL.NOMCOM, " +
                        "CL.FIEL, " +
                        "CL.TELEFONO2, " +
                        "CL.EMAIL1, " +
                        "CL.EMAIL2, " +
                        "CL.CONTACTO1, " +
                        "CL.TELCON1, " +
                        "CL.EMAILCON1, " +
                        "CL.CONTACTO2, " +
                        "CL.TELCON2, " +
                        "CL.EMAILCON2, " +
                        "CL.FINALIDAD, " +
                        "CL.INSTFIDUC, " +
                        "CL.PATFID, " +
                        "CL.APORT, " +
                        "CL.ACTVUL " + 
                        "FROM CL " +
                        "WHERE CL.CDGEM = '" + empresa + "' " +
                        "AND CL.CODIGO = '" + acred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION ESPECIFICA DEL CREDITO REVOLVENTE
    public string getInfoCredRevolvente(string acred, string autorizado)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CRR.AUTORIZAPE " +
                       ",NOMBREC(NULL,NULL,'I','N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMAUT " +
                       ",TO_CHAR(CRR.AUTORIZADO,'DD/MM/YYYY') FAUTORIZADO " +
                       ",TO_CHAR(CRR.INICIO,'DD/MM/YYYY') FINICIO " +
                       ",TO_CHAR(CRR.FIN,'DD/MM/YYYY') FFIN " +
                       ",CRR.MONTO " +
                       ",TO_CHAR(CRR.FINPRC,'DD/MM/YYYY') FFINPRC " +
                       ",PRC.CDGPCR " +
                       ",PRC.CDGTPC " +
                       ",PRC.PLAZO " +
                       "FROM CRR, PE, PRC " +
                       "WHERE CRR.CDGEM = '" + empresa + "' " +
                       "AND CRR.CDGCL = '" + acred + "' " +
                       "AND CRR.AUTORIZADO = '" + autorizado + "' " +
                       "AND PE.CDGEM = CRR.CDGEM " +
                       "AND PE.CODIGO = CRR.AUTORIZAPE " +
                       "AND PRC.CDGEM = CRR.CDGEM " +
                       "AND PRC.CDGCL = CRR.CDGCL " +
                       "AND PRC.AUTORCRR = CRR.AUTORIZADO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRESTAMO INDIVIDUAL
    public string getInfoPrnAcred(string acred, string ciclo)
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
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DEL PRESTAMO INDIVIDUAL
    public string getInfoPrnDispAcred(string acred, string ciclo, string autorizado, string sec)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT PRC.*, " +
                       "TO_CHAR(PRC.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(PRC.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                       "TO_CHAR(PRC.AUTORCRR, 'DD/MM/YYYY') FAUTORCRR " +
                       "FROM PRC_DISPOSICION PRC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND AUTORCRR = '" + autorizado + "' " +
                       "AND SECUENCIA = '" + sec + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA SOLICITUD INDIVIDUAL
    public string getInfoSolicAcred(string acred, string ciclo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SC.*, " +
                       "TO_CHAR(SC.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SC.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                       "TO_CHAR(SC.AUTORCRR, 'DD/MM/YYYY') FAUTORCRR, " +
                       "(SELECT NOMBREC(NULL, NULL, 'I', 'A', NOMBRE1, NOMBRE2, PRIMAPE, SEGAPE) FROM PERSONA WHERE CDGEM = SC.CDGEM AND CODIGO = SC.AVAL) NOMAVAL " +
                       "FROM SC " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND CLNS = 'I' " +
                       "AND CICLO = '" + ciclo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA SOLICITUD
    public string getInfoSolicRevAcred(string acred, string ciclo, string sec, string autorizado)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SD.*, " +
                       "TO_CHAR(SD.SOLICITUD, 'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SD.INICIO, 'DD/MM/YYYY') FECINICIO, " +
                       "TO_CHAR(SD.AUTORCRR, 'DD/MM/YYYY') FAUTORCRR " +
                       "FROM SC_DISPOSICION SD " +
                       "WHERE SD.CDGEM = '" + empresa + "' " +
                       "AND SD.CDGCL = '" + acred + "' " +
                       "AND SD.CICLO = '" + ciclo + "' " +
                       "AND SD.SECUENCIA = '" + sec + "' " +
                       "AND SD.AUTORCRR = '" + autorizado + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS QUE CUMPLAN CON LOS CRITERIOS
    public string getListaAcred(string usuario, string codigo, string aPaterno, string aMaterno)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryCodigo = string.Empty;
        string queryGrupo = string.Empty;
        string xml = "";

        query = "SELECT CL.* , " +
                "CL.CODIGO CDGCL, " +
                "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL, " +
                "CL.CDGCO COORD, " +
                "DECODE(CN.CDGNS,NULL,'Individual','Grupo') TIPOPREST, " +
                "NULL CDGNS, " +
                "NULL GRUPO, " +
                "CO.NOMBRE NOMCO, " +
                "CN.FIN, " + 
                "'Activo' ESTATUS1 " +
                "FROM CL, CN, CO, PE " +
                "WHERE  CL.CDGEM = '" + empresa + "' " +
                "AND CO.CDGEM(+) = '" + empresa + "' " +
                "AND CL.CDGCO IN (SELECT CDGCO COORD FROM PCO WHERE CDGEM = '" + empresa + "' AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM = PE.CDGEM " +
                "AND PE.CODIGO =  '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE =  '" + usuario + "' ) OR (PE.PUESTO = 'A'  AND CL.CDGOCPE =  '" + usuario + "' ) OR (PE.PUESTO <> 'A')) " +
                "AND CL.CDGEM  = CN.CDGEM(+) " +
                "AND CL.CODIGO = CN.CDGCL(+) " +
                "AND CL.CODIGO LIKE UPPER( '" + codigo + "%' ) " +
                "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + aPaterno + "%' )) " +
                "AND CO.CDGEM(+) = CL.CDGEM " +
                "AND CO.CODIGO (+)= CL.CDGCO " +
                "AND NVL(UPPER(CL.SEGAPE),' ') LIKE UPPER( '" + aMaterno + "%' ) " +
                "AND CN.FIN(+) IS NULL " +
                "AND DECODE(CN.CDGNS,NULL,'Individual','Grupo') = 'Individual' " +
                "UNION SELECT CL.*, " +
                "CL.CODIGO CDGCL, " +
                "NOMBREC(CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL, " +
                "DECODE (CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO) COORD, " +
                "DECODE(CN.CDGNS,NULL,'Individual','Grupo') TIPOPREST, " +
                "CN.CDGNS, " +
                "NS.NOMBRE GRUPO, " +
                "(SELECT CO.NOMBRE FROM CO WHERE CDGEM = '" + empresa + "' AND CO.CODIGO = DECODE (CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO)) NOMCO, " +
                "CN.FIN, " +
                "DECODE(CN.ESTATUS,'A','Activo','C','Cambio','B','Baja') ESTATUS1 " +
                "FROM CL, CN, NS, CO, PE " +
                "WHERE  CL.CDGEM  =  '" + empresa + "' " +
                "AND NS.CDGEM =  '" + empresa + "' " +
                "AND CO.CDGEM(+)=  '" + empresa + "' " +
                "AND CL.CDGEM  = CN.CDGEM(+) " +
                "AND CL.CODIGO = CN.CDGCL(+) " +
                "AND CL.CODIGO LIKE UPPER( '" + codigo + "%' ) " +
                "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + aPaterno + "%' )) " +
                "AND NS.CDGEM(+) = CN.CDGEM " +
                "AND NS.CODIGO(+) = CN.CDGNS " +
                "AND CO.CDGEM(+) = NS.CDGEM " +
                "AND CO.CODIGO(+) = NS.CDGCO " +
                "AND NVL(UPPER(CL.SEGAPE),' ') LIKE UPPER( '" + aMaterno + "%' ) " +
                "AND CN.FIN(+) IS NULL " +
                "AND DECODE(CN.CDGNS,NULL,'Individual','Grupo') = 'Grupo' " +
                "AND NS.CDGCO IN (SELECT CDGCO COORD FROM PCO WHERE CDGEM = '" + empresa + "' AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM = PE.CDGEM " +
                "AND PE.CODIGO =  '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE =  '" + usuario + "' ) OR (PE.PUESTO = 'A'  AND CL.CDGOCPE =  '" + usuario + "' ) OR (PE.PUESTO <> 'A')) ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA INFORMACION GENERAL DE LOS ACREDITADOS INDIVIDUALES (SIN GRUPO ASIGNADO) QUE CUMPLAN CON LOS CRITERIOS DE BUSQUEDA
    public string getListaAcredInd(string usuario, string codigo, string nombre, string aPaterno)
    {
        DataSet dref = new DataSet();
        string empresa = cdgEmpresa;
        string query = string.Empty;
        string queryCodigo = string.Empty;
        string queryNombre = string.Empty;
        string queryPaterno = string.Empty;
        string xml = "";

        if (nombre != "")
            queryNombre = "AND NVL(UPPER(CL.NOMBRE1),' ') LIKE UPPER( '" + nombre + "%' ) ";
        if(aPaterno != "")
            queryPaterno = "AND (UPPER(CL.PRIMAPE) LIKE UPPER( '" + aPaterno + "%' )) ";

        query = "SELECT CL.* " +
                ",CL.CODIGO CDGCL " +
                ",NOMBREC (CL.CDGEM,CL.CODIGO,'I','A','','','','') NOMBRE_CL " +
                ",CL.CDGCO COORD " +
                ",CL.CDGOCPE ASESOR " +
                ",(SELECT NOMBREC(NULL, NULL, 'I', 'A', NOMBRE1, NOMBRE2, PRIMAPE, SEGAPE) FROM PE WHERE CDGEM = CL.CDGEM AND CODIGO = CL.CDGOCPE) NOMASESOR " +
                ",'Individual' TIPOPREST " +
                ",NULL CDGNS " +
                ",NULL GRUPO " +
                ",CO.NOMBRE NOMCO " +
                ",NULL FIN " +
                ",'Activo' ESTATUS1 " +
                "FROM CL, CO, PE " +
                "WHERE CL.CDGEM = '" + empresa + "' " +
                "AND CL.CODIGO LIKE UPPER ('" + codigo + "%') " +
                queryNombre +
                queryPaterno +
                "AND CL.CDGCO IN (SELECT CDGCO " +
                                 "FROM PCO " +
                                 "WHERE CDGEM = '" + empresa + "' " +
                                 "AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM(+) = CL.CDGEM " +
                "AND CO.CODIGO(+) = CL.CDGCO " +
                "AND PE.CDGEM = CO.CDGEM " +
                "AND PE.CODIGO = '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE = '" + usuario + "') " +
                      "OR (PE.PUESTO = 'A' AND CL.CDGOCPE = '" + usuario + "') " +
                      "OR (PE.PUESTO <> 'A')) " +
                "UNION " +
                "SELECT CL.* " +
                ",CL.CODIGO CDGCL " +
                ",NOMBREC(CL.CDGEM, CL.CODIGO,'I','A','','','','') NOMBRE_CL " +
                ",DECODE(CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO) COORD " +
                ",DECODE(CL.CDGOCPE, NULL, NS.CDGACPE, CL.CDGOCPE) ASESOR " +
                ",(SELECT NOMBREC(NULL, NULL, 'I', 'A', NOMBRE1, NOMBRE2, PRIMAPE, SEGAPE) FROM PE WHERE CDGEM = CL.CDGEM AND CODIGO = DECODE(CL.CDGOCPE, NULL, NS.CDGACPE, CL.CDGOCPE)) NOMASESOR " +
                ",DECODE(CN.CDGNS, NULL, 'Individual', 'Grupo') TIPOPREST " +
                ",CN.CDGNS " +
                ",NS.NOMBRE GRUPO " +
                ",(SELECT CO.NOMBRE " +
                  "FROM CO " +
                  "WHERE CDGEM = '" + empresa + "' " +
                  "AND CO.CODIGO = DECODE (CL.CDGCO, NULL, NS.CDGCO, CL.CDGCO)) NOMCO " +
                ",CN.FIN " +
                ",DECODE (CN.ESTATUS, 'A', 'Activo', 'C', 'Cambio', 'B', 'Baja') ESTATUS1 " +
                "FROM CL, CN, NS, CO, PE " +
                "WHERE CL.CDGEM = '" + empresa + "' " +
                "AND CL.CODIGO LIKE UPPER ('" + codigo + "%') " +
                queryNombre +
                queryPaterno +
                "AND CN.CDGEM(+) = CL.CDGEM " +
                "AND CN.CDGCL(+) = CL.CODIGO " +
                "AND NS.CDGEM(+) = CN.CDGEM " +
                "AND NS.CODIGO(+) = CN.CDGNS " +
                "AND NS.CDGCO IN (SELECT CDGCO COORD " +
                                 "FROM PCO " +
                                 "WHERE CDGEM = '" + empresa + "' " +
                                 "AND CDGPE = '" + usuario + "') " +
                "AND CO.CDGEM(+) = NS.CDGEM " +
                "AND CO.CODIGO(+) = NS.CDGCO " +
                "AND CN.FIN(+) IS NULL " +
                "AND DECODE (CN.CDGNS, NULL, 'Individual', 'Grupo') = 'Grupo' " +
                "AND PE.CDGEM = CL.CDGEM " +
                "AND PE.CODIGO = '" + usuario + "' " +
                "AND ((PE.PUESTO = 'A' AND CL.CDGPRPE = '" + usuario + "') " +
                      "OR (PE.PUESTO = 'A' AND CL.CDGOCPE = '" + usuario + "') " +
                      "OR (PE.PUESTO <> 'A'))";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //OBTIENE LA LISTA DE CREDITOS REVOLVENTES REGISTRADOS PARA EL ACREDITADO
    public string getListaCredRevolvente(string acred)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT CRR.* " +
                ",TO_CHAR(CRR.AUTORIZADO,'DD/MM/YYYY') FAUTORIZADO " +
                ",TO_CHAR(CRR.INICIO,'DD/MM/YYYY') FINICIO " +
                ",TO_CHAR(CRR.FIN,'DD/MM/YYYY') FFIN " +
                ",TO_CHAR(CRR.FINPRC,'DD/MM/YYYY') FFINPRC " +
                "FROM CRR " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGCL = '" + acred + "' " +
                "ORDER BY AUTORIZADO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA QUE OBTIENE LOS REGISTROS DE GARANTIA DEL ACREDITADO
    public string getListaGarantiaAcred(string acred)
    {
        DataSet dref = new DataSet();

        string empresa = cdgEmpresa;
        string query = string.Empty;
        string xml = "";

        query = "SELECT * " +
                "FROM GARANTIA_PRENDARIA " +
                "WHERE CDGEM = '" + empresa + "' " +
                "AND CDGCLNS = '" + acred + "' " +
                "AND CLNS = 'I'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS PERSONAS RELACIONADAS CON EL ACREDITADO
    public string getListaPersonasRelac(string acred, string tipo)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CP.CDGPERSONA CODIGO " +
                       ",(SELECT NOMBREC(NULL, NULL, 'I', 'N', P.NOMBRE1, P.NOMBRE2, P.PRIMAPE, P.SEGAPE) FROM PERSONA P WHERE P.CDGEM = CP.CDGEM AND P.CODIGO = CP.CDGPERSONA) NOMBRE " +
                       "FROM CL_PERSONA CP " +
                       "WHERE CP.CDGEM = '" + empresa + "' " +
                       "AND CP.CDGCL =  '" + acred + "' " +
                       "AND CP.TIPO = '" + tipo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE SOLICITUDES CORRESPONDIENTES A LA DISPOSCION SELECCIONADA
    public string getListaSolicDispAcred(string acred)
    {
        DataSet dref = new DataSet();

        string queryCodigo = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT SD.*, " +
                       "TO_CHAR(SD.SOLICITUD,'DD/MM/YYYY') FECSOLIC, " +
                       "TO_CHAR(SD.INICIO,'DD/MM/YYYY') FECENTRE, " +
                       "TO_CHAR(SD.AUTORCRR,'DD/MM/YYYY') FAUTORCRR, " +
                       "DECODE(SD.SITUACION,'A','Autorizado','D','Devolución  total','R','Rechazado','S','Solicitado') NSOLICITUD, " +
                       "NVL(MULTPER,1) MULTPER2 " +
                       "FROM SC_DISPOSICION SD " +
                       "WHERE SD.CDGEM = '" + empresa + "' " +
                       "AND SD.CDGCL =  '" + acred + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CODIGO DEL NUEVO PROYECTO DE INVERSION INDIVIDUAL 
    public string getNvoProyecto(string acred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT LTRIM(TO_CHAR(TO_NUMBER(NVL(MAX(PROYECTO),'0'))+1,'000')) CODIGO " +
                       "FROM PI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCLNS = '" + acred + "' " +
                       "AND CLNS = 'I'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LOS PROYECTOS DE INVERSION REGISTRADOS PARA EL ACREDITADO
    public string getProyAcred(string acred)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CDGCL, " +
                       "PROYECTO, " +
                       "NOMBRE " +
                       "FROM PI " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       //"AND CDGCL IN (SELECT CDGCL FROM CN WHERE CDGEM = '" + empresa + "'  AND CDGNS = '" + grupo + "' AND CN.ESTATUS <> 'B' AND FIN IS NULL) " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND CLNS = 'I' " +
                       "UNION SELECT null, '000','Ninguno' FROM DUAL " +
                       "ORDER BY PROYECTO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getSituacionPresAcred(string acred, string ciclo, string autorizado)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strTabla = string.Empty;
        string strAut = string.Empty;

        if (autorizado == "" || autorizado == null)
        {
            strTabla = "FROM PRC ";
            strAut = "";
        }
        else
        {
            strTabla = "FROM PRC_DISPOSICION ";
            strAut = "AND AUTORCRR = '" + autorizado + "' ";
        }

        string query = "SELECT * " +
                       strTabla +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCL = '" + acred + "' " +
                       "AND CICLO = '" + ciclo + "' " +
                       "AND SITUACION = 'A'" +
                       strAut;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
