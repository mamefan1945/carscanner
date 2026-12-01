package defpackage;

import java.util.Iterator;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class kl extends fl {
    public final Iterable a;

    public kl(Iterable iterable, CoroutineContext coroutineContext, int i, ch chVar) {
        super(coroutineContext, i, chVar);
        this.a = iterable;
    }

    @Override // defpackage.fl
    public final Object b(ae1 ae1Var, Continuation continuation) {
        rs1 rs1Var = new rs1(ae1Var);
        Iterator it = this.a.iterator();
        while (it.hasNext()) {
            oh.a(ae1Var, null, null, new hl((Flow) it.next(), rs1Var, null, (byte) 4), 3);
        }
        return w82.INSTANCE;
    }

    @Override // defpackage.fl
    public final fl c(CoroutineContext coroutineContext, int i, ch chVar) {
        return new kl(this.a, coroutineContext, i, chVar);
    }

    @Override // defpackage.fl
    public final ae1 d(CoroutineScope coroutineScope) throws Throwable {
        CoroutineContext coroutineContext = this.context;
        int i = this.capacity;
        Function2 hlVar = new hl((Object) this, (Continuation) null, (byte) 3);
        ch chVar = ch.SUSPEND;
        tt ttVar = tt.DEFAULT;
        ae1 ae1Var = new ae1(ys.b(coroutineScope, coroutineContext), pw2.a(i, 4, chVar));
        ae1Var.b0(ttVar, ae1Var, hlVar);
        return ae1Var;
    }
}
