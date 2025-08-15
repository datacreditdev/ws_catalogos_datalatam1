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
/// Descripción breve de CatalogosGenerales
/// </summary>
public class CatalogosGenerales
{
    Parameters oP = new Parameters();
    Engine oE = new Engine();
    Funciones func = new Funciones();
    public string cdgEmpresa;

	public CatalogosGenerales()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //EXTRAE LAS ACTIVIDADES ECONOMICAS REGISTRADAS
    public string getActividadEconomica(string sector, string giro)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string strSector = string.Empty;
        string strGiro = string.Empty;

        if (sector != "")
            strSector = "AND CDGSE = '" + sector + "' ";
        if (giro != "")
            strGiro = "AND CDGGI = '" + giro + "'";

        string query = "SELECT (AE.CODIGO || '|' || AE.CDGSE || '|' || AE.CDGGI) CODIGO " +
                       ",AE.NOMBRE " +
                       "FROM AE " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       strSector +
                       strGiro;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA LAS ACTIVIDADES DE OPERACION REGISTRADAS
    public string getActividadOperacion()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_ACT_OPERACION " +
                       "ORDER BY DESCRIPCION";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS ASESORES SEGUN EL COORDINADOR SELECCIONADO 
    public string getAsesor(string coord)
    {

        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        if (coord == "")
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                   "PE.NOMBRE1, " +
                   "PE.NOMBRE2, " +
                   "PE.PRIMAPE, " +
                   "PE.SEGAPE, " +
                   "PE.CODIGO " +
                   "FROM PE " +
                   "WHERE CDGEM = '" + empresa + "' " +
                   "AND ACTIVO = 'S' " +
                   "AND CODIGO IN (SELECT UT.CDGPE FROM UT, TUS WHERE TUS.CODIGO = UT.CDGTUS AND TUS.CODIGO IN ('OCOF', 'CMOCA') AND UT.CDGEM = TUS.CDGEM AND TUS.CDGEM = '" + empresa + "') " +
                   "ORDER BY NOMBREC";
        }
        else
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                   "PE.NOMBRE1, " +
                   "PE.NOMBRE2, " +
                   "PE.PRIMAPE, " +
                   "PE.SEGAPE, " +
                   "PE.CODIGO " +
                   "FROM PE " +
                   "WHERE PE.CDGEM = '" + empresa + "' " +
                   "AND PE.ACTIVO = 'S' " +
                   "AND PE.CALLE = (SELECT TELEFONO FROM PE A WHERE A.CDGEM = PE.CDGEM AND A.CODIGO = '" + coord + "') " +
                   "AND PE.CODIGO IN (SELECT UT.CDGPE FROM UT, TUS WHERE TUS.CODIGO = UT.CDGTUS AND TUS.CODIGO IN ('OCOF', 'CMOCA') AND UT.CDGEM = TUS.CDGEM AND TUS.CDGEM = '" + empresa + "') " +
                   "ORDER BY NOMBREC";
        }
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS ASESORES QUE CORRESPONDEN A LA SUCURSAL INDICADA
    public string getAsesorSucursal(string sucursal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        if (sucursal == "" || sucursal == null)
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                           "PE.NOMBRE1, " +
                           "PE.NOMBRE2, " +
                           "PE.PRIMAPE, " +
                           "PE.SEGAPE, " +
                           "PE.CODIGO " +
                           "FROM PE " +
                           "WHERE PE.CDGEM = '" + empresa + "' " +
                           "AND ACTIVO = 'S' " +
                           "ORDER BY NOMBRE";
        }
        else
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                           "PE.NOMBRE1, " +
                           "PE.NOMBRE2, " +
                           "PE.PRIMAPE, " +
                           "PE.SEGAPE, " +
                           "PE.CODIGO " +
                           "FROM PE, PCO " +
                           "WHERE PE.CDGEM = '" + empresa + "' " +
                           "AND PE.ACTIVO = 'S' " +
                           //"AND PE.CODIGO IN (SELECT UT.CDGPE FROM UT, TUS WHERE TUS.CODIGO = UT.CDGTUS AND TUS.CODIGO IN ('OCOF', 'CMOCA') AND UT.CDGEM = TUS.CDGEM AND TUS.CDGEM = '" + empresa + "') " +
                           "AND PE.PUESTO = 'A' " +
                           "AND PCO.CDGPE = PE.CODIGO " +
                           "AND PCO.CDGCO = '" + sucursal + "' " +
                           "AND PCO.CDGEM = PE.CDGEM " +
                           "ORDER BY NOMBRE";
        }
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE BANCOS DISPONIBLES SEGUN LA EMPRESA
    public string getBancos()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM IB " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA LAS BANCOS DISPONIBLES PARA REALIZAR DISPERSIONES
    public string getBancoDispersion()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_BANCO " +
                       "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS BASES DE CALCULO DISPONIBLES
    public string getBaseCalc()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_BASE_CALCULO " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS CAUSAS DE DESERCION DE LOS ACREDITADOS
    public string getCausaBajaAcred()
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT * " +
                       "FROM CAT_BAJA_ACRED";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS CAUSAS DE LISTA NEGRA DE LOS ACREDITADOS
    public string getCausaListaNegra(string tipo)
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT * " +
                       "FROM CAT_CAUSA_LISTA_NEGRA " +
                       "WHERE TIPO = '" + tipo + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE LAS CAUSAS DE RECHAZO DE LOS ACREDITADOS
    public string getCausaRechazo()
    {
        DataSet dref = new DataSet();
        string xml = "";
        
        string query = "SELECT * " +
                       "FROM CAT_CAUSA_RECHAZO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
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

    //EXTRAE LAS COLONIAS QUE CUMPLEN CON LOS CRITERIOS SELECCIONADOS
    public string getColonia(string entidad, string municipio, string localidad, string codPostal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string cod = "";

        if (codPostal != "")
        {
            cod = "AND CODIGO IN (SELECT DISTINCT CODIGO FROM COL WHERE CDGPOSTAL = '" + codPostal + "')";
        }

        string query = "SELECT CODIGO, " +
                       "NOMBRE, " +
                       "CDGPOSTAL " +
                       "FROM COL " +
                       "WHERE CDGEF = '" + entidad + "' " +
                       "AND CDGMU = '" + municipio + "' " +
                       "AND CDGLO = '" + localidad + "' " +
                       cod;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getCoordinacion()
    {
        int iRes = 0;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        string query = "SELECT * " +
                       "FROM CO " +
                       "WHERE CDGEM = '" + empresa + "'";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA INFORMACION DE LOS COORDINADORES DE DETERMINADA SUCURSAL
    public string getCoordinador(string sucursal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        if (sucursal == "")
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                    "PE.NOMBRE1, " +
                    "PE.NOMBRE2, " +
                    "PE.PRIMAPE, " +
                    "PE.SEGAPE, " +
                    "PE.CODIGO " +
                    "FROM PE " +
                    "WHERE PE.CDGEM = '" + empresa + "' " +
                    "AND PE.ACTIVO = 'S' " +
                    "AND PE.PUESTO = 'C' " +
                    "AND (SELECT COUNT(*) FROM PE A WHERE A.CDGEM = PE.CDGEM AND A.CALLE = TO_CHAR(PE.TELEFONO) AND A.PUESTO IN ('A')) > 0 " +
                    "ORDER BY NOMBRE";
        }
        else
        {
            query = "SELECT NOMBREC(NULL,NULL,NULL,'A',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE, " +
                    "PE.NOMBRE1, " +
                    "PE.NOMBRE2, " +
                    "PE.PRIMAPE, " +
                    "PE.SEGAPE, " +
                    "PE.CODIGO " +
                    "FROM PE, PCO " +
                    "WHERE PE.CDGEM = '" + empresa + "' " +
                    "AND PE.ACTIVO = 'S' " +
                    "AND PE.PUESTO = 'C' " +
                    "AND (SELECT COUNT(*) FROM PE A WHERE A.CDGEM = PE.CDGEM AND A.CALLE = TO_CHAR(PE.TELEFONO) AND A.PUESTO IN ('A') AND A.CDGCO = PCO.CDGCO) > 0 " +
                    "AND PCO.CDGEM = PE.CDGEM " +
                    "AND PCO.CDGPE = PE.CODIGO " +
                    "AND PCO.CDGCO = '" + sucursal + "' " +
                    "ORDER BY NOMBRE";
        }
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LA DIRECCION QUE TIENE REGISTRADA LA SUCURSAL
    public string getDirSucursal(string sucursal)
    {
        int iRes = 0;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        string query = "SELECT CO.CODIGO, " +
                       "CO.NOMBRE, " +
                       "CO.CALLE, " +
                       "CO.CDGEF, " +
                       "CO.CDGMU, " +
                       "CO.CDGLO, " +
                       "CO.CDGCOL, " +
                       "EF.NOMBRE AS ENTFED, " +
                       "MU.NOMBRE AS MUNIC, " +
                       "LO.NOMBRE AS LOC, " +
                       "COL.NOMBRE AS COL, " +
                       "COL.CDGPOSTAL AS CDGPOSTAL " +
                       "FROM CO, EF, MU, LO, COL " +
                       "WHERE CO.CDGEM = '" + empresa + "' " +
                       "AND CO.CODIGO = '" + sucursal + "' " +
                       "AND EF.CODIGO = CO.CDGEF " +                         //busqueda de Entidad Federativa
                       "AND MU.CODIGO = CO.CDGMU AND MU.CDGEF = EF.CODIGO " +  //busqueda de Municipio
                       "AND LO.CODIGO = CO.CDGLO AND LO.CDGEF = EF.CODIGO AND LO.CDGMU = MU.CODIGO " +  //busqueda de localidad
                       "AND COL.CODIGO = CO.CDGCOL AND COL.CDGEF = EF.CODIGO AND COL.CDGMU = MU.CODIGO AND COL.CDGLO = LO.CODIGO";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE EL NUMERO DE DIAS POSTERIORES A LA FECHA DE SOLICITUD 
    //EN QUE SE PUEDE ENTREGAR O INICIAR UN PRESTAMO
    public string getDiasEntrega()
    {
        string empresa = cdgEmpresa;
        string diasEnt = ConfigurationManager.AppSettings.Get("diasEntrega");

        return diasEnt;
    }

    //METODO QUE EXTRAE LAS DEPENDENCIAS OFICIALES
    public string getDependenciaOficial()
    {
        int iRes = 0;
        string query = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        query = "SELECT * " +
                "FROM DOF";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE INFORMACION DEL DESTINO DE LOS RECURSOS DE LA ACTIVIDAD ECONOMICA DEL ACREDITADO
    public string getDestinoRecursos()
    {
        int iRes = 0;
        string query = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        query = "SELECT * " +
                "FROM CAT_DESTINO_REC";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS DATOS DE DIRECCION SEGUN EL CODIGO POSTAL
    public string getDirCodPostal(string codPostal)
    {
        int iRes = 0;
        string xml = "";
        DataSet dref = new DataSet();

        string query = "SELECT COL.CODIGO CDGCOL, " +
                       "COL.CDGEF, " +
                       "COL.CDGMU, " +
                       "COL.CDGLO, " +
                       "EF.NOMBRE ENTFED, " +
                       "MU.NOMBRE MUNIC, " +
                       "LO.NOMBRE LOC, " +
                       "COL.NOMBRE COL " +
                       "FROM EF, MU, LO, COL " +
                       "WHERE COL.CDGPOSTAL = '" + codPostal + "' " +
                       "AND EF.CODIGO = COL.CDGEF " +                         //busqueda de Entidad Federativa
                       "AND MU.CODIGO = COL.CDGMU AND MU.CDGEF = EF.CODIGO " +  //busqueda de Municipio
                       "AND LO.CODIGO = COL.CDGLO AND LO.CDGEF = EF.CODIGO AND LO.CDGMU = MU.CODIGO";  //busqueda de localidad  

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LA DISTRIBUCION DE INTERESES DISPONIBLES
    public string getDistribucionInteres()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM FDI " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LAS ENTIDADES FEDERATIVAS DISPONIBLES EN EL CATALOGO
    public string getEntFed()
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT CODIGO, " +
                       "NOMBRE, " +
                       "CDGCURP " +
                       "FROM EF";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LAS EXCEPCIONES DE AUTORIZACION DE CREDITO DISPONIBLES
    public string getExcepcion()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_EXCEPCION_CRED " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA LISTA DE FIGURAS DE FIDEICOMISO
    public string getFiguraFideicomiso()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO, " +
                       "NOMBRE " +
                       "FROM CAT_FIGURA_FIDEICOMISO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL GIRO CORRESPONDIENTE A EL SECTOR INDICADO
    public string getGiro(string sector)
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

    //EXTRAE LOS GERENTES REGIONALES DISPONIBLES
    public string getGteRegional()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT NOMBREC(NULL,NULL,NULL,'N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMBREC " +
                       ",CODIGO " +
                       ",CLAVE " +
                       "FROM PE " +
                       "WHERE PE.CDGEM =  '" + empresa + "' " +
                       "AND PUESTO = 'S' " +
                       "AND ACTIVO = 'S' " +
                       "ORDER BY PE.PRIMAPE, PE.SEGAPE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA INFORMACION DE LOS CONTROLES SEMANALES DE UN ASESOR ESPECIFICO
    public string getHorarioReunion()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string query = string.Empty;

        query = "SELECT FNHORARIO(1) HORAMIN " +
                ",FNHORARIO(2) HORAMAX " +
                "FROM DUAL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LA ACTIVIDAD ECONOMICA ESPECIFICADA
    public string getInfoActividadEconomica(string sector, string giro, string actEco)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT AE.* " +
                       ",SE.NOMBRE NOMSE " +
                       ",GI.NOMBRE NOMGI " +
                       "FROM AE, SE, GI " +
                       "WHERE AE.CDGEM = '" + empresa + "' " +
                       "AND AE.CDGSE = '" + sector + "' " +
                       "AND AE.CDGGI = '" + giro + "' " +
                       "AND AE.CODIGO = '" + actEco + "' " +
                       "AND SE.CODIGO = AE.CDGSE " +
                       "AND GI.CDGEM = AE.CDGEM " +
                       "AND GI.CDGSE = AE.CDGSE " +
                       "AND GI.CODIGO = AE.CDGGI";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS TIPOS DE PRODUCTO DISPONIBLES EN LA EMPRESA
    public string getInstrumentoCredito()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TI.CODIGO " +
                       ",TI.DESCRIPCION " +
                       ",NVL(VTI.TASA,0) TASA " +
                       ",TI.TIPO " +
                       ",DECODE(TI.TIPO,'R','RECARGO','C','CRÉDITO','A','AHORRO','F','FONDEO') DESCTIPO " +
                       "FROM TI, VTI " +
                       "WHERE TI.CDGEM = VTI.CDGEM(+) " +
                       "AND TI.CODIGO = VTI.CDGTI(+) " +
                       "AND VTI.VALHASTA IS NULL " +
                       "AND TI.CDGEM =  '" + empresa + "' " +
                       "UNION " +
                       "SELECT 'NG' CODIGO " +
                       ",'Ninguno' DESCRIPCION " +
                       ",0 TASA " +
                       ",'' TIPO " +
                       ",'' DESCTIPO " +
                       "FROM DUAL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS TIPOS DE PRODUCTO DISPONIBLES EN LA EMPRESA
    public string getInstCreditoFondeo()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TI.CODIGO " +
                       ",TI.DESCRIPCION " +
                       ",NVL(VTI.TASA,0) TASA " +
                       ",TI.TIPO " +
                       ",DECODE(TI.TIPO,'R','RECARGO','C','CRÉDITO','A','AHORRO','F','FONDEO') DESCTIPO " +
                       "FROM TI, VTI " +
                       "WHERE TI.CDGEM = VTI.CDGEM(+) " +
                       "AND TI.CODIGO = VTI.CDGTI(+) " +
                       "AND VTI.VALHASTA IS NULL " +
                       "AND TI.CDGEM =  '" + empresa + "' " +
                       "AND TI.TIPO = 'F'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CATALOGO DE JUSTIFICACIONES DE AJUSTES
    public string getJustificaAjuste(string tipo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_MOVS_AJUSTE " +
                       "WHERE TIPO = '" + tipo + "' " +
                       "ORDER BY DESCRIPCION";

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

    //EXTRAE LA INFORMACION DE LAS LINEAS DE CREDITO REGISTRADAS DE CIERTA ORGANIZACION FONDEADORA
    public string getOrgFond()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT ORF.* " +
                       ",NOMBREC(NULL,NULL,NULL,'N',NOMBRE1,NOMBRE2,PRIMAPE,SEGAPE) NOMBRE " +
                       "FROM ORF " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE INFORMACION DEL ORIGEN DE LOS RECURSOS DEL ACREDITADO
    public string getOrigenRecursos()
    {
        int iRes = 0;
        string query = string.Empty;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        query = "SELECT * " +
                "FROM CAT_ORIGEN_REC";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);

        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LAS LOCALIDADES CORRESPONDIENTES A LA ENTIDAD Y MUNICIPIO
    public string getLocalidad(string entFed, string municipio, string codPostal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string cod = "";

        if (codPostal != "")
        {
            cod = "AND CODIGO IN (SELECT DISTINCT CDGLO FROM COL WHERE CDGPOSTAL = '" + codPostal + "')";
        }

        string query = "SELECT CODIGO, " +
                       "NOMBRE, " +
                       "CDGTEL " +
                       "FROM LO " +
                       "WHERE CDGEF = '" + entFed + "' " +
                       "AND CDGMU = '" + municipio + "' " +
                       cod;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS METODOS DE COBRO DE INTERES DISPONIBLES
    public string getMetodoCobroInteres()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO " +
                       ",NOMBRE " +
                       ",TASAFIJA " +
                       ",TEXTO " +
                       "FROM MCI";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL TIPO DE MONEDA DISPONIBLE EN LA EMPRESA
    public string getMoneda()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM MO " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CATALOGO DE MOVIMIENTOS DE EXCEDENTE
    public string getMovsExcedente()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_DEV_EXCEDENTE";
        
        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE EL CATALOGO DE MOVIMIENTOS DE GARANTIA 
    public string getMovsGarantia()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_MOVS_GAR " +
                       "WHERE TIPO = 'D'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }



    //EXTRAE LOS MUNICIPIOS CORRESPONDIENTES A LA ENTIDAD 
    public string getMunicipio(string entFed, string codPostal)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string cod = "";

        if (codPostal != "")
        {
            cod = "AND CODIGO IN (SELECT DISTINCT CDGMU FROM COL WHERE CDGPOSTAL = '" + codPostal + "')";
        }

        string query = "SELECT CODIGO, " +
                       "NOMBRE " +
                       "FROM MU " +
                       "WHERE CDGEF = '" + entFed + "' " +
                       cod;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS PAISES DISPONIBLES EN EL CATALOGO
    public string getNivelEscolar()
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT * " +
                       "FROM PAI";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA INFORMACION DE LOS PAISES DISPONIBLES EN EL CATALOGO
    public string getPais()
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT CODIGO, " +
                       "UPPER(NOMBRE) NOMBRE, " +
                       "GENTILICIO " +
                       "FROM PAI";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS PRODUCTOS DE CREDITO DISPONIBLES EN LA EMPRESA
    public string getProductoCredito(string tipoProd, string coord)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;
        string queryCoord = string.Empty;

        //if (coord != "" && coord != null)
            //queryCoord = "AND PCR.CDGFDI = (SELECT INDICE FROM CO WHERE CDGEM = PCR.CDGEM AND CODIGO = '" + coord + "')";

        string query = "SELECT PCR.*, " +
                       "TO_CHAR(PCR.VALIDOHASTA,'DD/MM/YYYY') FVALIDO " +
                       "FROM PCR " +
                       "WHERE PCR.CDGEM = '" + empresa + "' " +
                       "AND PCR.CDGTPC = '" + tipoProd + "' " +
                       queryCoord;

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS REGIMENES DE CAPITAL
    public string getRegimenCapital()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_REGIMEN_CAPITAL " +
                       "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METDO QUE EXTRAE LOS SECTORES DISPONIBLES
    public string getSector()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM SE " +
                       "WHERE CDGEM = '" + empresa + "' ";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE CONSULTA LA LISTA DE SUPERVISORES DE COBRANZA   
    public string getSupervisor()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CODIGO, " +
                       "NOMBREC(NULL,NULL,NULL,'N',PE.NOMBRE1,PE.NOMBRE2,PE.PRIMAPE,PE.SEGAPE) NOMBREC " +
                       "FROM PE " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO IN (SELECT DISTINCT TELEFONO FROM CO WHERE CDGEM = '" + empresa + "')";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS TIPOS DE CARGO DE COMISION
    public string getTipoCargo()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_TIPO_CARGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LOS TIPOS DE CREDITO DISPONIBLES EN LA EMPRESA
    public string getTipoCredito()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM TCR " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA LA LISTA DE TIPOS DE PERSONA
    public string getTipoPersona()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_TIPO_PERSONA";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE EXTRAE LOS TIPOS DE PRODUCTO DISPONIBLES EN LA EMPRESA
    public string getTipoProducto()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM TPC " +
                       "WHERE CDGEM = '" + empresa + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //METODO QUE BUSCA LOS TIPOS DE PRODUCTO QUE COINCIDEN CON LOS CRITERIOS
    public string getTipoProducto(string codigo, string tipoProd)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT TPC.CDGEM, " +
                       "TPC.CODIGO, " +
                       "TPC.NOMBRE, " +
                       "COUNT(PCR.CODIGO) TOTAL " +
                       "FROM TPC, PCR " +
                       "WHERE TPC.CDGEM = '" + empresa + "' " +
                       "AND TPC.CDGEM = PCR.CDGEM(+) " +
                       "AND TPC.CODIGO = PCR.CDGTPC(+) " +
                       "AND TPC.CODIGO LIKE '" + codigo + "%' " +
                       "AND TPC.NOMBRE LIKE '" + tipoProd + "%' " +
                       "GROUP BY TPC.CDGEM, TPC.CODIGO, TPC.NOMBRE " +
                       "ORDER BY TPC.CODIGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getValidaHora()
    {
        DataSet dref = new DataSet();
        string xml = "";

        string query = "SELECT TO_CHAR(SYSDATE,'DD/MM/YYYY HH24:MI:SS') FECHA " +
                       "FROM DUAL";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

}
