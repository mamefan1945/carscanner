package defpackage;

import androidx.room.TransactionScope;
import androidx.sqlite.SQLiteConnection;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ga1 implements TransactionScope, ui1 {
    public final /* synthetic */ ma1 a;

    public ga1(ma1 ma1Var) {
        this.a = ma1Var;
    }

    @Override // defpackage.ui1
    public final SQLiteConnection c() {
        return this.a.b;
    }

    @Override // androidx.room.PooledConnection
    public final Object d(String str, Function1 function1, Continuation continuation) {
        return this.a.d(str, function1, continuation);
    }
}
