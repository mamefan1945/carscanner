package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class un1 extends b02 implements Function2 {
    public /* synthetic */ Object e;
    public final /* synthetic */ Function2 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public un1(Function2 function2, Continuation continuation) {
        super(2, continuation);
        this.f = function2;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        un1 un1Var = new un1(this.f, continuation);
        un1Var.e = obj;
        return un1Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((un1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        d72.y(obj);
        g gVar = ((CoroutineScope) this.e).getCoroutineContext().get(e.Key);
        gVar.getClass();
        e eVar = (e) gVar;
        pp ppVar = new pp(true);
        Continuation continuation = null;
        ppVar.J(null);
        tg0 tg0Var = tg0.INSTANCE;
        tt ttVar = tt.UNDISPATCHED;
        t2 t2Var = new t2((Object) ppVar, (Object) this.f, continuation, (byte) 6);
        CoroutineContext coroutineContextB = ys.b(tg0Var, eVar);
        ttVar.getClass();
        k br0Var = ttVar == tt.LAZY ? new br0(coroutineContextB, t2Var) : new rx1(coroutineContextB, true);
        br0Var.b0(ttVar, br0Var, t2Var);
        while (ppVar.G() instanceof qk0) {
            try {
                return ph.a(eVar, new dc(ppVar, continuation, (byte) 4));
            } catch (InterruptedException unused) {
            }
        }
        Object objG = ppVar.G();
        if (objG instanceof qk0) {
            my1.k("This job has not completed yet");
            return null;
        }
        if (objG instanceof sp) {
            throw ((sp) objG).cause;
        }
        return qn0.a(objG);
    }
}
