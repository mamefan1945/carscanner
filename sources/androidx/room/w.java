package androidx.room;

import defpackage.b02;
import defpackage.s52;
import defpackage.w82;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w extends b02 implements Function2 {
    public byte e;
    public /* synthetic */ Object f;
    public final /* synthetic */ s52 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public w(s52 s52Var, Continuation continuation) {
        super(2, continuation);
        this.g = s52Var;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        w wVar = new w(this.g, continuation);
        wVar.f = obj;
        return wVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((w) e((Transactor) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code restructure failed: missing block: B:19:0x0050, code lost:
    
        if (r8 == r0) goto L20;
     */
    @Override // defpackage.je
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object k(java.lang.Object r8) {
        /*
            r7 = this;
            qt r0 = defpackage.qt.COROUTINE_SUSPENDED
            byte r1 = r7.e
            r2 = 0
            r3 = 2
            r4 = 1
            if (r1 == 0) goto L1f
            if (r1 == r4) goto L17
            if (r1 != r3) goto L11
            defpackage.d72.y(r8)     // Catch: android.database.SQLException -> L56
            goto L53
        L11:
            java.lang.String r7 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r7)
            return r2
        L17:
            java.lang.Object r1 = r7.f
            androidx.room.Transactor r1 = (androidx.room.Transactor) r1
            defpackage.d72.y(r8)
            goto L32
        L1f:
            defpackage.d72.y(r8)
            java.lang.Object r8 = r7.f
            r1 = r8
            androidx.room.Transactor r1 = (androidx.room.Transactor) r1
            r7.f = r1
            r7.e = r4
            java.lang.Boolean r8 = r1.b(r7)
            if (r8 != r0) goto L32
            goto L52
        L32:
            java.lang.Boolean r8 = (java.lang.Boolean) r8
            boolean r8 = r8.booleanValue()
            if (r8 == 0) goto L3d
            b50 r7 = defpackage.b50.INSTANCE
            return r7
        L3d:
            androidx.room.Transactor$SQLiteTransactionType r8 = androidx.room.Transactor.SQLiteTransactionType.IMMEDIATE     // Catch: android.database.SQLException -> L56
            hl r4 = new hl     // Catch: android.database.SQLException -> L56
            s52 r5 = r7.g     // Catch: android.database.SQLException -> L56
            r6 = 13
            r4.<init>(r5, r2, r6)     // Catch: android.database.SQLException -> L56
            r7.f = r2     // Catch: android.database.SQLException -> L56
            r7.e = r3     // Catch: android.database.SQLException -> L56
            java.lang.Object r8 = r1.a(r8, r4, r7)     // Catch: android.database.SQLException -> L56
            if (r8 != r0) goto L53
        L52:
            return r0
        L53:
            java.util.Set r8 = (java.util.Set) r8     // Catch: android.database.SQLException -> L56
            return r8
        L56:
            b50 r7 = defpackage.b50.INSTANCE
            return r7
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.room.w.k(java.lang.Object):java.lang.Object");
    }
}
