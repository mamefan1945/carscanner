package defpackage;

import androidx.room.TransactionScope;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class em1 extends b02 implements Function2 {
    public String[] e;
    public int f;
    public int g;
    public byte h;
    public /* synthetic */ Object i;
    public final /* synthetic */ boolean j;
    public final /* synthetic */ String[] k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public em1(boolean z, String[] strArr, Continuation continuation) {
        super(2, continuation);
        this.j = z;
        this.k = strArr;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        em1 em1Var = new em1(this.j, this.k, continuation);
        em1Var.i = obj;
        return em1Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((em1) e((TransactionScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:17:0x004c  */
    /* JADX WARN: Code duplicated, block: B:21:0x0074  */
    /* JADX WARN: Code restructure failed: missing block: B:13:0x003f, code lost:
    
        if (androidx.room.TransactorKt.execSQL(r1, "PRAGMA defer_foreign_keys = TRUE", r9) == r0) goto L19;
     */
    /* JADX WARN: Code restructure failed: missing block: B:18:0x006f, code lost:
    
        if (androidx.room.TransactorKt.execSQL(r6, r10, r9) == r0) goto L19;
     */
    /* JADX WARN: Code restructure failed: missing block: B:19:0x0071, code lost:
    
        return r0;
     */
    /* JADX WARN: Instruction removed from duplicated block: B:17:0x004c, please report this as an issue */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:18:0x006f -> B:20:0x0072). Please report as a decompilation issue!!! */
    @Override // defpackage.je
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object k(java.lang.Object r10) {
        /*
            r9 = this;
            qt r0 = defpackage.qt.COROUTINE_SUSPENDED
            byte r1 = r9.h
            r2 = 2
            r3 = 1
            if (r1 == 0) goto L29
            if (r1 == r3) goto L21
            if (r1 != r2) goto L1a
            int r1 = r9.g
            int r4 = r9.f
            java.lang.String[] r5 = r9.e
            java.lang.Object r6 = r9.i
            androidx.room.TransactionScope r6 = (androidx.room.TransactionScope) r6
            defpackage.d72.y(r10)
            goto L72
        L1a:
            java.lang.String r9 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r9)
            r9 = 0
            return r9
        L21:
            java.lang.Object r1 = r9.i
            androidx.room.TransactionScope r1 = (androidx.room.TransactionScope) r1
            defpackage.d72.y(r10)
            goto L42
        L29:
            defpackage.d72.y(r10)
            java.lang.Object r10 = r9.i
            r1 = r10
            androidx.room.TransactionScope r1 = (androidx.room.TransactionScope) r1
            boolean r10 = r9.j
            if (r10 == 0) goto L42
            r9.i = r1
            r9.h = r3
            java.lang.String r10 = "PRAGMA defer_foreign_keys = TRUE"
            java.lang.Object r10 = androidx.room.TransactorKt.execSQL(r1, r10, r9)
            if (r10 != r0) goto L42
            goto L71
        L42:
            java.lang.String[] r10 = r9.k
            int r4 = r10.length
            r5 = 0
            r6 = r1
            r1 = r4
            r4 = r5
            r5 = r10
        L4a:
            if (r4 >= r1) goto L74
            r10 = r5[r4]
            java.lang.StringBuilder r7 = new java.lang.StringBuilder
            java.lang.String r8 = "DELETE FROM `"
            r7.<init>(r8)
            r7.append(r10)
            r10 = 96
            r7.append(r10)
            java.lang.String r10 = r7.toString()
            r9.i = r6
            r9.e = r5
            r9.f = r4
            r9.g = r1
            r9.h = r2
            java.lang.Object r10 = androidx.room.TransactorKt.execSQL(r6, r10, r9)
            if (r10 != r0) goto L72
        L71:
            return r0
        L72:
            int r4 = r4 + r3
            goto L4a
        L74:
            w82 r9 = defpackage.w82.INSTANCE
            return r9
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.em1.k(java.lang.Object):java.lang.Object");
    }
}
