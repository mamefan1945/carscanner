package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jm1 extends b02 implements Function2 {
    public boolean e;
    public /* synthetic */ Object f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ gj h;
    public final /* synthetic */ lm1 i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public jm1(RoomDatabase roomDatabase, gj gjVar, lm1 lm1Var, Continuation continuation) {
        super(2, continuation);
        this.g = roomDatabase;
        this.h = gjVar;
        this.i = lm1Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        jm1 jm1Var = new jm1(this.g, this.h, this.i, continuation);
        jm1Var.f = obj;
        return jm1Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((jm1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        Continuation continuation;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            g gVar = ((CoroutineScope) this.f).getCoroutineContext().get(e.Key);
            gVar.getClass();
            e eVar = (e) gVar;
            CoroutineContext coroutineContextPlus = eVar.plus(new h42(eVar));
            CoroutineContext coroutineContextPlus2 = coroutineContextPlus.plus(new c22(coroutineContextPlus, this.g.getSuspendingTransactionContext()));
            gj gjVar = this.h;
            this.f = gjVar;
            this.e = true;
            obj = oh.b(coroutineContextPlus2, this.i, this);
            if (obj == qtVar) {
                return qtVar;
            }
            continuation = gjVar;
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            continuation = (Continuation) this.f;
            d72.y(obj);
        }
        continuation.resumeWith(obj);
        return w82.INSTANCE;
    }
}
