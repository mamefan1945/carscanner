package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lm0 extends pl1 {
    public byte b;
    public final /* synthetic */ Function2 c;
    public final /* synthetic */ Continuation d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public lm0(Continuation continuation, Continuation continuation2, Function2 function2) {
        super(continuation);
        this.c = function2;
        this.d = continuation2;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.b;
        if (b != 0) {
            if (b != 1) {
                my1.k("This coroutine had already completed");
                return null;
            }
            this.b = (byte) 2;
            d72.y(obj);
            return obj;
        }
        this.b = (byte) 1;
        d72.y(obj);
        Function2 function2 = this.c;
        function2.getClass();
        d72.e(2, function2);
        return function2.invoke(this.d, this);
    }
}
