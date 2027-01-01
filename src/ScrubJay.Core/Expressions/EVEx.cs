using System.Linq.Expressions;

namespace ScrubJay.Expressions;

public class ExpressionValueExtractor<T> : ExpressionVisitor
{
    private readonly List<T> _extracted = new List<T>(capacity: 0);
    private readonly Func<object?, Option<T>> _toExtract;

    public ExpressionValueExtractor(Func<object?, Option<T>> toExtract)
    {
        _toExtract = toExtract.ThrowIfNull();
    }

    private void Extract(object? obj)
    {
        if (_toExtract(obj).IsSome(out var extracted))
        {
            var t = Anything.GetType(extracted);
            var s = Anything.ToString(extracted);

            _extracted.Add(extracted);
        }
    }

    public IReadOnlyList<T> ExtractAll(Expression expression)
    {
        _extracted.Clear();
        this.Visit(expression);
        return _extracted;
    }

    [return: NotNullIfNotNull(nameof(node))]
    public override Expression? Visit(Expression? node)
    {
        Extract(node?.Type);
        return base.Visit(node);
    }

    protected override Expression VisitBinary(BinaryExpression node)
    {
        return base.VisitBinary(node);
    }

    protected override Expression VisitBlock(BlockExpression node)
    {
        return base.VisitBlock(node);
    }

    protected override CatchBlock VisitCatchBlock(CatchBlock node)
    {
        return base.VisitCatchBlock(node);
    }

    protected override Expression VisitConditional(ConditionalExpression node)
    {
        return base.VisitConditional(node);
    }

    protected override Expression VisitConstant(ConstantExpression node)
    {
        return base.VisitConstant(node);
    }

    protected override Expression VisitDebugInfo(DebugInfoExpression node)
    {
        return base.VisitDebugInfo(node);
    }

    protected override Expression VisitDefault(DefaultExpression node)
    {
        return base.VisitDefault(node);
    }

    protected override Expression VisitDynamic(DynamicExpression node)
    {
        return base.VisitDynamic(node);
    }

    protected override ElementInit VisitElementInit(ElementInit node)
    {
        return base.VisitElementInit(node);
    }

    protected override Expression VisitExtension(Expression node)
    {
        return base.VisitExtension(node);
    }

    protected override Expression VisitGoto(GotoExpression node)
    {
        return base.VisitGoto(node);
    }

    protected override Expression VisitIndex(IndexExpression node)
    {
        return base.VisitIndex(node);
    }

    protected override Expression VisitInvocation(InvocationExpression node)
    {
        return base.VisitInvocation(node);
    }

    protected override Expression VisitLabel(LabelExpression node)
    {
        return base.VisitLabel(node);
    }

    [return: NotNullIfNotNull(nameof(node))]
    protected override LabelTarget? VisitLabelTarget(LabelTarget? node)
    {
        return base.VisitLabelTarget(node);
    }

    protected override Expression VisitLambda<D>(Expression<D> lambdaExpression)
    {
        Extract(lambdaExpression.Name);
        Extract(lambdaExpression.ReturnType);

        return base.VisitLambda(lambdaExpression);
    }

    protected override Expression VisitListInit(ListInitExpression node)
    {
        return base.VisitListInit(node);
    }

    protected override Expression VisitLoop(LoopExpression node)
    {
        return base.VisitLoop(node);
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        Extract(node.Member);

        return base.VisitMember(node);
    }

    protected override MemberAssignment VisitMemberAssignment(MemberAssignment node)
    {
        return base.VisitMemberAssignment(node);
    }

    protected override MemberBinding VisitMemberBinding(MemberBinding node)
    {
        return base.VisitMemberBinding(node);
    }

    protected override Expression VisitMemberInit(MemberInitExpression node)
    {
        return base.VisitMemberInit(node);
    }

    protected override MemberListBinding VisitMemberListBinding(MemberListBinding node)
    {
        return base.VisitMemberListBinding(node);
    }

    protected override MemberMemberBinding VisitMemberMemberBinding(MemberMemberBinding node)
    {
        return base.VisitMemberMemberBinding(node);
    }

    protected override Expression VisitMethodCall(MethodCallExpression node)
    {
        Extract(node.Method);

        return base.VisitMethodCall(node);
    }

    protected override Expression VisitNew(NewExpression node)
    {
        return base.VisitNew(node);
    }

    protected override Expression VisitNewArray(NewArrayExpression node)
    {
        return base.VisitNewArray(node);
    }

    protected override Expression VisitParameter(ParameterExpression node)
    {
        Extract(node.Name);
        
        return base.VisitParameter(node);
    }

    protected override Expression VisitRuntimeVariables(RuntimeVariablesExpression node)
    {
        return base.VisitRuntimeVariables(node);
    }

    protected override Expression VisitSwitch(SwitchExpression node)
    {
        return base.VisitSwitch(node);
    }

    protected override SwitchCase VisitSwitchCase(SwitchCase node)
    {
        return base.VisitSwitchCase(node);
    }

    protected override Expression VisitTry(TryExpression node)
    {
        return base.VisitTry(node);
    }

    protected override Expression VisitTypeBinary(TypeBinaryExpression node)
    {
        return base.VisitTypeBinary(node);
    }

    protected override Expression VisitUnary(UnaryExpression node)
    {
        return base.VisitUnary(node);
    }
}