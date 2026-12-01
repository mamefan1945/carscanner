package androidx.room;

import defpackage.b02;
import defpackage.w82;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s extends b02 implements Function2 {
    public byte e;
    public /* synthetic */ Object f;
    public final /* synthetic */ RoomDatabase g;
    public final /* synthetic */ boolean h;
    public final /* synthetic */ String[] i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s(RoomDatabase roomDatabase, boolean z, String[] strArr, Continuation continuation) {
        super(2, continuation);
        this.g = roomDatabase;
        this.h = z;
        this.i = strArr;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        s sVar = new s(this.g, this.h, this.i, continuation);
        sVar.f = obj;
        return sVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((s) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:18:0x005d  */
    /* JADX WARN: Code duplicated, block: B:21:0x006d A[PHI: r1
  0x006d: PHI (r1v7 androidx.room.Transactor) = (r1v4 androidx.room.Transactor), (r1v4 androidx.room.Transactor), (r1v9 androidx.room.Transactor) binds: [B:17:0x005b, B:19:0x006a, B:10:0x002f] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:24:0x0084 A[PHI: r1
  0x0084: PHI (r1v10 androidx.room.Transactor) = (r1v7 androidx.room.Transactor), (r1v12 androidx.room.Transactor) binds: [B:22:0x0081, B:9:0x0027] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:27:0x0090 A[PHI: r1 r9
  0x0090: PHI (r1v13 androidx.room.Transactor) = (r1v10 androidx.room.Transactor), (r1v15 androidx.room.Transactor) binds: [B:25:0x008d, B:8:0x001e] A[DONT_GENERATE, DONT_INLINE]
  0x0090: PHI (r9v13 java.lang.Object) = (r9v12 java.lang.Object), (r9v0 java.lang.Object) binds: [B:25:0x008d, B:8:0x001e] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:29:0x0098  */
    /* JADX WARN: Code duplicated, block: B:32:0x00a6 A[PHI: r1
  0x00a6: PHI (r1v16 androidx.room.Transactor) = (r1v13 androidx.room.Transactor), (r1v18 androidx.room.Transactor) binds: [B:30:0x00a3, B:7:0x0015] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code restructure failed: missing block: B:33:0x00b1, code lost:
    
        if (androidx.room.TransactorKt.execSQL(r1, "VACUUM", r8) == r0) goto L34;
     */
    @Override // defpackage.je
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object k(java.lang.Object r9) {
        /*
            Method dump skipped, instruction units count: 208
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.room.s.k(java.lang.Object):java.lang.Object");
    }
}
