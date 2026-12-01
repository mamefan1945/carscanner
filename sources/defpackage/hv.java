package defpackage;

import androidx.room.RoomDatabase;
import androidx.room.Transactor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hv extends b02 implements Function2 {
    public Transactor.SQLiteTransactionType e;
    public byte f;
    public /* synthetic */ Object g;
    public final /* synthetic */ boolean h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ RoomDatabase j;
    public final /* synthetic */ Function2 k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hv(RoomDatabase roomDatabase, boolean z, boolean z2, Function2 function2, Continuation continuation) {
        super(2, continuation);
        this.h = z;
        this.i = z2;
        this.j = roomDatabase;
        this.k = function2;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        hv hvVar = new hv(this.j, this.h, this.i, this.k, continuation);
        hvVar.g = obj;
        return hvVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((hv) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:37:0x00a1 A[DONT_INVERT, PHI: r1 r13
  0x00a1: PHI (r1v10 androidx.room.Transactor) = (r1v7 androidx.room.Transactor), (r1v14 androidx.room.Transactor) binds: [B:35:0x009e, B:14:0x002d] A[DONT_GENERATE, DONT_INLINE]
  0x00a1: PHI (r13v13 java.lang.Object) = (r13v11 java.lang.Object), (r13v0 java.lang.Object) binds: [B:35:0x009e, B:14:0x002d] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:38:0x00a3  */
    /* JADX WARN: Code duplicated, block: B:41:0x00ae  */
    /* JADX WARN: Code duplicated, block: B:44:0x00b9  */
    /* JADX WARN: Code duplicated, block: B:46:0x00c1 A[RETURN] */
    /* JADX WARN: Code restructure failed: missing block: B:30:0x0085, code lost:
    
        if (r13.c(r12) == r0) goto L49;
     */
    @Override // defpackage.je
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object k(java.lang.Object r13) {
        /*
            Method dump skipped, instruction units count: 204
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.hv.k(java.lang.Object):java.lang.Object");
    }
}
