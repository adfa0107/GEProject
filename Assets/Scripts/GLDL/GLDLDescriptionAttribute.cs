namespace GLDL
{
    /// <summary>
    /// GLDL Constraint 클래스에 대한 설명을 제공하는 커스텀 어트리뷰트입니다.
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public class GLDLDescriptionAttribute : System.Attribute
    {
        public string Description { get; }

        public GLDLDescriptionAttribute(string description)
        {
            Description = description;
        }
    }
}
