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
public class CatalogosGeneralesPLD
{
    Engine oE = new Engine();
    Parameters oP = new Parameters();
    Funciones func = new Funciones();
    public string cdgEmpresa;

	public CatalogosGeneralesPLD()
	{
        cdgEmpresa = ConfigurationManager.AppSettings.Get("Empresa");
	}

    //EXTRAE LOS REGISTROS DEL CATALOGO DE FACTORES DE RIESGO (PLD)
    public string getFactorRiesgo()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_FACTOR_RIESGO";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS REGISTROS DEL CATALOGO DE TIPO DE CRITERIO DE RIESGO (PLD)
    public string getTipoCritRiesgo(string factor)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_TIPO_CRITERIO " +
                       "WHERE CDGFR = '" + factor + "'";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //EXTRAE LOS REGISTROS DEL CATALOGO DE CRITERIO DE RIESGO (PLD)
    public string getCriterioRiesgo(string tipo)
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_CRITERIO_RIESGO " +
                       "WHERE CDGTIPOCRIT = '" + tipo + "' " +
                       "ORDER BY DESCRIPCION";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }

    //CONSULTA LAS ALERTAS DE PLD DISPONIBLES
    public string getAlertaPLD()
    {
        DataSet dref = new DataSet();
        string xml = "";
        string empresa = cdgEmpresa;

        string query = "SELECT * " +
                       "FROM CAT_ALERTA_PLD " +
                       "ORDER BY DESCRIPCION";

        int iRes = oE.ExecuteDS(ref dref, query, CommandType.Text);
        if (iRes == 1)
            xml = dref.GetXml();
        return xml;
    }
}
