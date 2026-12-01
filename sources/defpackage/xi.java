package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class xi extends fl {
    public final Function2 a;
    public final Function2 b;

    public xi(Function2 function2, CoroutineContext coroutineContext, int i, ch chVar) {
        super(coroutineContext, i, chVar);
        this.a = function2;
        this.b = function2;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    @Override // defpackage.fl
    public final Object b(ae1 ae1Var, Continuation continuation) {
        wi wiVar;
        if (continuation instanceof wi) {
            wiVar = (wi) continuation;
            int i = wiVar.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                wiVar.g = i - Integer.MIN_VALUE;
            } else {
                wiVar = new wi(this, (ss) continuation);
            }
        } else {
            wiVar = new wi(this, (ss) continuation);
        }
        Object obj = wiVar.e;
        Object obj2 = qt.COROUTINE_SUSPENDED;
        int i2 = wiVar.g;
        if (i2 == 0) {
            d72.y(obj);
            wiVar.d = ae1Var;
            wiVar.g = 1;
            Object objInvoke = this.a.invoke(ae1Var, wiVar);
            if (objInvoke != obj2) {
                objInvoke = w82.INSTANCE;
            }
            if (objInvoke == obj2) {
                return obj2;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            ae1Var = wiVar.d;
            d72.y(obj);
        }
        if (ae1Var.d.w()) {
            return w82.INSTANCE;
        }
        my1.k("'awaitClose { yourCallbackOrListener.cancel() }' should be used in the end of callbackFlow block.\nOtherwise, a callback/listener may leak in case of external cancellation.\nSee callbackFlow API documentation for the details.");
        return null;
    }

    @Override // defpackage.fl
    public final fl c(CoroutineContext coroutineContext, int i, ch chVar) {
        return new xi(this.b, coroutineContext, i, chVar);
    }

    @Override // defpackage.fl
    public final String toString() {
        return "block[" + this.a + "] -> " + super.toString();
    }
}
