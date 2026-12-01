package defpackage;

import androidx.room.Transactor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class la1 extends b02 implements Function1 {
    public boolean e;
    public final /* synthetic */ ma1 f;
    public final /* synthetic */ Transactor.SQLiteTransactionType g;
    public final /* synthetic */ Function2 h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public la1(ma1 ma1Var, Transactor.SQLiteTransactionType sQLiteTransactionType, Function2 function2, Continuation continuation) {
        super(1, continuation);
        this.f = ma1Var;
        this.g = sQLiteTransactionType;
        this.h = function2;
    }

    @Override // defpackage.je
    public final Continuation i(Continuation continuation) {
        return new la1(this.f, this.g, this.h, continuation);
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        return ((la1) i((Continuation) obj)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            this.e = true;
            Object objE = this.f.e(this.g, this.h, this);
            return objE == qtVar ? qtVar : objE;
        }
        if (z) {
            d72.y(obj);
            return obj;
        }
        my1.k("call to 'resume' before 'invoke' with coroutine");
        return null;
    }
}
