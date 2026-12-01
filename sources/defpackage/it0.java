package defpackage;

import androidx.concurrent.futures.CallbackToFutureAdapter;
import java.util.concurrent.CancellationException;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class it0 extends b02 implements Function2 {
    public boolean e;
    public /* synthetic */ Object f;
    public final /* synthetic */ Function2 g;
    public final /* synthetic */ CallbackToFutureAdapter.Completer h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public it0(Function2 function2, CallbackToFutureAdapter.Completer completer, Continuation continuation) {
        super(2, continuation);
        this.g = function2;
        this.h = completer;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        it0 it0Var = new it0(this.g, this.h, continuation);
        it0Var.f = obj;
        return it0Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((it0) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        CallbackToFutureAdapter.Completer completer = this.h;
        try {
            if (!z) {
                d72.y(obj);
                CoroutineScope coroutineScope = (CoroutineScope) this.f;
                Function2 function2 = this.g;
                this.e = true;
                obj = function2.invoke(coroutineScope, this);
                if (obj == qtVar) {
                    return qtVar;
                }
            } else {
                if (!z) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                d72.y(obj);
            }
            completer.set(obj);
        } catch (CancellationException unused) {
            completer.setCancelled();
        } catch (Throwable th) {
            completer.setException(th);
        }
        return w82.INSTANCE;
    }
}
