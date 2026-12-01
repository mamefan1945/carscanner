package defpackage;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.Observer;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ya0 extends b02 implements Function2 {
    public byte e;
    public /* synthetic */ Object f;
    public final /* synthetic */ LiveData g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ya0(LiveData liveData, Continuation continuation) {
        super(2, continuation);
        this.g = liveData;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        ya0 ya0Var = new ya0(this.g, continuation);
        ya0Var.f = obj;
        return ya0Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((ya0) e((ae1) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0, types: [byte] */
    /* JADX WARN: Type inference failed for: r1v1, types: [androidx.lifecycle.Observer] */
    /* JADX WARN: Type inference failed for: r1v10 */
    /* JADX WARN: Type inference failed for: r1v4 */
    /* JADX WARN: Type inference failed for: r1v9 */
    @Override // defpackage.je
    public final Object k(Object obj) throws Throwable {
        Observer observer;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        ?? r1 = this.e;
        Continuation continuation = null;
        LiveData liveData = this.g;
        byte b = 1;
        try {
            if (r1 == 0) {
                d72.y(obj);
                final ae1 ae1Var = (ae1) this.f;
                Observer observer2 = new Observer() { // from class: wa0
                    @Override // androidx.lifecycle.Observer
                    public final void onChanged(Object obj2) {
                        ae1Var.j(obj2);
                    }
                };
                uz uzVar = uz.INSTANCE;
                zu0 immediate = av0.dispatcher.getImmediate();
                xa0 xa0Var = new xa0(liveData, observer2, continuation, (byte) 0);
                this.f = observer2;
                this.e = (byte) 1;
                observer = observer2;
                if (oh.b(immediate, xa0Var, this) == qtVar) {
                }
                return qtVar;
            }
            if (r1 == 1) {
                Observer observer3 = (Observer) this.f;
                d72.y(obj);
                observer = observer3;
            } else {
                if (r1 != 2) {
                    if (r1 != 3) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    Throwable th = (Throwable) this.f;
                    d72.y(obj);
                    throw th;
                }
                Observer observer4 = (Observer) this.f;
                d72.y(obj);
                r1 = observer4;
            }
            throw new tp();
            this.f = observer;
            this.e = (byte) 2;
            r1 = observer;
            if (wx.a(this) == qtVar) {
                return qtVar;
            }
            throw new tp();
        } catch (Throwable th2) {
            uz uzVar2 = uz.INSTANCE;
            zu0 immediate2 = av0.dispatcher.getImmediate();
            z61 z61Var = z61.INSTANCE;
            immediate2.getClass();
            CoroutineContext coroutineContextD = f.d(immediate2, z61Var);
            xa0 xa0Var2 = new xa0(liveData, r1, continuation, b);
            this.f = th2;
            this.e = (byte) 3;
            if (oh.b(coroutineContextD, xa0Var2, this) != qtVar) {
                throw th2;
            }
        }
    }
}
