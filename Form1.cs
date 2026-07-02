namespace projeto_form
{
    public partial class Form1 : Form
    {
        Cursos cursos;
        Gestao_professores gestao_professores;
        Classecs classes;
        tabela_alunos alunos;
        public Form1()
        {
            InitializeComponent();
        }

        private void cursosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursos cursos = new Cursos();
            cursos.ShowDialog();
        }

        private void gestãoProfessoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Gestao_professores gestao_Professores = new Gestao_professores();
            gestao_Professores.ShowDialog();
        }

        private void classesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Classecs classes = new Classecs();
            classes.ShowDialog();
        }

        private void professoresToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void alunosGestãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabela_alunos alunos = new tabela_alunos();
            alunos.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Banco.dml(@" 
CREATE TABLE IF NOT EXISTS Horario_aula (
    id_horario_escolar INTEGER PRIMARY KEY  ,
    turno NCHAR(15) NOT NULL DEFAULT 'indefinido',
    inicia_as TIME NOT NULL,
    termina_as TIME NOT NULL,  
    class_turma INTEGER NOT NULL DEFAULT 0,
    data DATE NOT NULL,
    materia_professor NVARCHAR(120) NOT NULL DEFAULT 'erro',
    professor_responsavel INTEGER NOT NULL DEFAULT 0,
    presente BOOLEAN NOT NULL DEFAULT 0,    
    alunos_presentes TEXT NULL,
    alunos_ausentes TEXT NULL,
    FOREIGN KEY (class_turma) REFERENCES classe(id_class) 
         ON UPDATE CASCADE ON DELETE SET NULL,
    FOREIGN KEY (professor_responsavel) REFERENCES professores(id_professor) 
        ON DELETE CASCADE ON UPDATE CASCADE,
    CHECK (termina_as > inicia_as)
);

CREATE TABLE IF NOT EXISTS cursos (
    id_curso INTEGER PRIMARY KEY  ,
    nome_curso NVARCHAR(120) NOT NULL UNIQUE 
);

CREATE TABLE IF NOT EXISTS professores (
    id_professor INTEGER PRIMARY KEY  ,
    nome NVARCHAR(120) NOT NULL,
    cpf VARCHAR(11) UNIQUE NOT NULL,
    materia_id INTEGER NOT NULL DEFAULT 0,
    materia_nome NVARCHAR(120) NOT NULL DEFAULT 'não encontrado',
    numero INTEGER NOT NULL DEFAULT 0,
    empregado bool not null default 0,
    data_cadastro DATE not null ,
    data_atualizacao DATE not null,
    email NCHAR(100) NOT NULL DEFAULT 'inconcluido',
    responsavel_classe INTEGER null default null ,
    foto_professor NCHAR(255) NULL,
    turno_classe_responsavel nchar(40) null default 0, 
    FOREIGN KEY (materia_id) REFERENCES cursos(id_curso) ON UPDATE CASCADE ON DELETE SET NULL
    FOREIGN KEY (responsavel_classe) REFERENCES cursos(id_class) ON UPDATE CASCADE ON DELETE SET NULL   
);

CREATE TABLE IF NOT EXISTS classe (
    id_class INTEGER PRIMARY KEY ,
    nome_classe VARCHAR(30) NOT NULL UNIQUE default 'não encontrado'
);

CREATE TABLE IF NOT EXISTS alunos (
    id_aluno INTEGER PRIMARY KEY  ,
    matricula CHAR(10) UNIQUE NOT NULL DEFAULT 'erro',
    nome NVARCHAR(120) NOT NULL DEFAULT 'erro',
    turno CHAR(15) NOT NULL DEFAULT 'indeterminado',
    classe INTEGER NOT NULL,
    dependencia BOOLEAN DEFAULT 0, 
    data_cadastro DATE not null ,
    data_atualizacao DATE not null,
    numero_chamada INTEGER  NOT NULL,
    foto_aluno NCHAR(255) null ,
        detalhes_aluno TEXT NOT NULL DEFAULT '{""infor_aulas"":[],""infor_notas"":[]}',
    FOREIGN KEY (classe) REFERENCES classe(id_class)  ON UPDATE CASCADE  ON DELETE SET null 
); 

CREATE INDEX IF NOT EXISTS index_alunos  
ON alunos (nome, id_aluno, turno, classe);

CREATE INDEX IF NOT EXISTS index_professores  
ON professores (nome, id_professor, empregado);

CREATE INDEX IF NOT EXISTS index_horario_escola  
ON Horario_aula (id_horario_escolar, inicia_as, termina_as, class_turma, data, professor_responsavel);

CREATE INDEX IF NOT EXISTS index_aluno_aulas 
ON alunos ((json_extract(detalhes_aluno, '$.infor_aulas')));

CREATE INDEX IF NOT EXISTS index_aluno_notas 
ON alunos ((json_extract(detalhes_aluno, '$.infor_notas')));
 

"); 
         }
    }
}
