package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lm1 extends b02 implements Function2 {
    public boolean e;
    public /* synthetic */ Object f;
    public final /* synthetic */ Function1 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lm1(Function1 function1, Continuation continuation) {
        super(2, continuation);
        this.g = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        lm1 lm1Var = new lm1(this.g, continuation);
        lm1Var.f = obj;
        return lm1Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((lm1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (z) {
            if (z) {
                d72.y(obj);
                return obj;
            }
            my1.k("call to 'resume' before 'invoke' with coroutine");
            return null;
        }
        d72.y(obj);
        if (((CoroutineScope) this.f).getCoroutineContext().get(h42.Key) == null) {
            my1.k("Expected a TransactionElement in the CoroutineContext but none was found.");
            return null;
        }
        this.e = true;
        Object objInvoke = this.g.invoke(this);
        return objInvoke == qtVar ? qtVar : objInvoke;
    }
}
