package defpackage;

import androidx.room.TransactionScope;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jv extends b02 implements Function2 {
    public final /* synthetic */ byte e;
    public /* synthetic */ Object f;
    public final /* synthetic */ Function1 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ jv(Continuation continuation, Function1 function1, byte b) {
        super(2, continuation);
        this.e = b;
        this.g = function1;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        byte b = this.e;
        Function1 function1 = this.g;
        switch (b) {
            case 0:
                jv jvVar = new jv(continuation, function1, (byte) 0);
                jvVar.f = obj;
                return jvVar;
            default:
                jv jvVar2 = new jv(continuation, function1, (byte) 1);
                jvVar2.f = obj;
                return jvVar2;
        }
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        TransactionScope transactionScope = (TransactionScope) obj;
        Continuation continuation = (Continuation) obj2;
        switch (this.e) {
            case 0:
                break;
        }
        return ((jv) e(transactionScope, continuation)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        byte b = this.e;
        Function1 function1 = this.g;
        switch (b) {
            case 0:
                d72.y(obj);
                TransactionScope transactionScope = (TransactionScope) this.f;
                transactionScope.getClass();
                return function1.invoke(((ui1) transactionScope).c());
            default:
                d72.y(obj);
                TransactionScope transactionScope2 = (TransactionScope) this.f;
                transactionScope2.getClass();
                return function1.invoke(((ui1) transactionScope2).c());
        }
    }
}
