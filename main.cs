using Godot;


public partial class main : Control
{
	private LineEdit _campo;
	private Label _pontos;

	public override void _Ready()
	{
		_campo = GetNode<LineEdit>("Caixa/Campo");
		_pontos = GetNode<Label>("Caixa/Pontos");

		_campo.TextChanged += AoDigitar;
		_campo.GrabFocus();
	}

	private void AoDigitar(string texto)
	{
		string palavra = texto.Trim().ToUpper();
		int pontos = Pontuacao.Pontuar(palavra);
		if (palavra == "")
		{
			_pontos.Text = "0 pontos";
			return;
		}

		if (pontos <= 1)
		{
			_pontos.Text = $"{palavra} - {pontos} ponto";
		}else{
		_pontos.Text = $"{palavra} - {pontos} pontos";
		}
	}
}
