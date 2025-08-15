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
/// Descripción breve de CatalogosUsuario
/// </summary>
public class CatalogosUsuario
{
    Parameters oP = new Parameters();
    Engine oE = new Engine();
    Funciones func = new Funciones();
    public string cdgEmpresa;

	public CatalogosUsuario()
	{   
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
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
                       "(CODIGO || ' ' || NOMBREC(CDGEM,CODIGO,'I','N',NULL,NULL,NULL,NULL)) AS descripcion " +
                       "FROM CL " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "ORDER BY NOMBRE1";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA LISTA DE ASESORES QUE TIENE DISPONIBLE EL USUARIO DEL SISTEMA
    public string getAsesorUsuario(string usuario)
    {
        int iRes = 0;
        string xml = "";
        string empresa = cdgEmpresa;
        DataSet dref = new DataSet();

        string query = "SELECT NOMBREC(NULL,NULL,NULL,'A',A.NOMBRE1,A.NOMBRE2,A.PRIMAPE,A.SEGAPE) AS NOMBREC, " +
                       "A.NOMBRE1, " +
                       "A.NOMBRE2, " +
                       "A.PRIMAPE, " +
                       "A.SEGAPE, " +
                       "A.CODIGO " +
                       "FROM PE A, PCO B " +
                       "WHERE A.CDGEM = '" + empresa + "' " +
                       "AND A.ACTIVO = 'S' " +
                       "AND A.CODIGO IN (SELECT UT.CDGPE FROM UT, TUS WHERE TUS.CODIGO = UT.CDGTUS AND TUS.CODIGO IN ('OCOF', 'CMOCA') AND UT.CDGEM = TUS.CDGEM AND TUS.CDGEM = '" + empresa + "') " +
                       "AND B.CDGCO IN (SELECT DISTINCT(CODIGO) FROM CO WHERE CDGEM = '" + empresa + "' AND CODIGO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM= '" + empresa + "')) " +
                       "AND B.CDGEM = A.CDGEM " +
                       "AND B.CDGPE = A.CODIGO " +
                       "GROUP BY A.NOMBRE1, A.NOMBRE2, A.PRIMAPE, A.SEGAPE, A.CODIGO " +
                       "ORDER BY NOMBREC";

        iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA(S) SUCURSALES QUE PERTENECE A LA REGION
    public string getSucursalRegionUsuario(string usuario, string region)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " + 
                       "FROM CO " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGRG = '" + region + "' " +
                       "AND CODIGO IN (SELECT CDGCO " +
                                      "FROM PCO " +
                                      "WHERE CDGPE = '" + usuario + "' " +
                                      "AND CDGEM = '" + empresa + "') " +
                       "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LA(S) SUCURSALES QUE EL USUARIO TIENE A SU DISPOSICION 
    public string getSucursalUsuario(string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CDGEM " +
                       ",CODIGO " +
                       ",NOMBRE " +
                       ",CDGPE " +
                       ",CDGRG " +
                       "FROM CO " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO IN (SELECT CDGCO " +
                                      "FROM PCO " +
                                      "WHERE CDGPE = '" + usuario + "' " +
                                      "AND CDGEM= '" + empresa + "') ORDER BY NOMBRE";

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

        string query = "SELECT CODIGO as id, " +
                       "NOMBRE, " +
                       "CDGCO AS suc, " +
                       "(CODIGO || ' ' || NOMBRE) AS descripcion " +
                       "FROM NS " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGCO IN (SELECT DISTINCT(PCO.CDGCO) FROM PCO WHERE PCO.CDGPE = '" + usuario + "' AND PCO.CDGEM = '" + empresa + "') " +
                       "ORDER BY NOMBRE";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    public string getInfoGrupoExp(string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM NS " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CDGACPE = '" + usuario + "'";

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

    //EXTRAE LA(S) REGION(ES) QUE EL USUARIO TIENE A SU DISPOSICION 
    public string getRegionUsuario(string usuario)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT CDGEM " +
                       ",CODIGO " +
                       ",NOMBRE " +
                       ",CDGPE " +
                       "FROM RG " +
                       "WHERE CDGEM = '" + empresa + "' " +
                       "AND CODIGO IN (SELECT DISTINCT CDGRG " +
                                      "FROM CO " +
                                      "WHERE CDGEM = '" + empresa + "' " +
                                      "AND CODIGO IN (SELECT CDGCO FROM PCO WHERE CDGPE = '" + usuario + "' AND CDGEM = '" + empresa + "'))";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
