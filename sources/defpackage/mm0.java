package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mm0 extends ss {
    public byte d;
    public final /* synthetic */ Function2 e;
    public final /* synthetic */ Continuation f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public mm0(Continuation continuation, CoroutineContext coroutineContext, Function2 function2, Continuation continuation2) {
        super(continuation, coroutineContext);
        this.e = function2;
        this.f = continuation2;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.d;
        if (b != 0) {
            if (b != 1) {
                my1.k("This coroutine had already completed");
                return null;
            }
            this.d = (byte) 2;
            d72.y(obj);
            return obj;
        }
        this.d = (byte) 1;
        d72.y(obj);
        Function2 function2 = this.e;
        function2.getClass();
        d72.e(2, function2);
        return function2.invoke(this.f, this);
    }
}
