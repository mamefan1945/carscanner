package defpackage;

import androidx.room.RoomDatabase;
import androidx.sqlite.db.SupportSQLiteQuery;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ue1 extends b02 implements Function2 {
    public final /* synthetic */ we1 e;
    public final /* synthetic */ SupportSQLiteQuery f;
    public final /* synthetic */ se0 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ue1(we1 we1Var, SupportSQLiteQuery supportSQLiteQuery, se0 se0Var, Continuation continuation) {
        super(2, continuation);
        this.e = we1Var;
        this.f = supportSQLiteQuery;
        this.g = se0Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new ue1(this.e, this.f, this.g, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((ue1) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        d72.y(obj);
        RoomDatabase.QueryCallback queryCallback = this.e.c;
        this.f.getSql();
        queryCallback.a();
        return w82.INSTANCE;
    }
}
