package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k52 extends b02 implements Function2 {
    public byte e;
    public /* synthetic */ Object f;
    public final /* synthetic */ s52 g;
    public final /* synthetic */ int[] h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ String[] j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public k52(s52 s52Var, int[] iArr, boolean z, String[] strArr, Continuation continuation) {
        super(2, continuation);
        this.g = s52Var;
        this.h = iArr;
        this.i = z;
        this.j = strArr;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        k52 k52Var = new k52(this.g, this.h, this.i, this.j, continuation);
        k52Var.f = obj;
        return k52Var;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((k52) e((FlowCollector) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code restructure failed: missing block: B:22:0x0063, code lost:
    
        if (defpackage.oh.b((kotlin.coroutines.CoroutineContext) r13, r4, r12) == r0) goto L28;
     */
    /* JADX WARN: Code restructure failed: missing block: B:27:0x0081, code lost:
    
        if (r13.c(r3, r12) == r0) goto L28;
     */
    @Override // defpackage.je
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object k(java.lang.Object r13) {
        /*
            r12 = this;
            qt r0 = defpackage.qt.COROUTINE_SUSPENDED
            byte r1 = r12.e
            r2 = 0
            int[] r8 = r12.h
            r9 = 3
            r3 = 2
            r4 = 1
            s52 r10 = r12.g
            if (r1 == 0) goto L33
            if (r1 == r4) goto L2b
            if (r1 == r3) goto L23
            if (r1 == r9) goto L1a
            java.lang.String r12 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r12)
            return r2
        L1a:
            defpackage.d72.y(r13)     // Catch: java.lang.Throwable -> L1f
            goto L84
        L1f:
            r0 = move-exception
            r12 = r0
            goto L8a
        L23:
            java.lang.Object r1 = r12.f
            kotlinx.coroutines.flow.FlowCollector r1 = (kotlinx.coroutines.flow.FlowCollector) r1
            defpackage.d72.y(r13)
            goto L66
        L2b:
            java.lang.Object r1 = r12.f
            kotlinx.coroutines.flow.FlowCollector r1 = (kotlinx.coroutines.flow.FlowCollector) r1
            defpackage.d72.y(r13)
            goto L53
        L33:
            defpackage.d72.y(r13)
            java.lang.Object r13 = r12.f
            kotlinx.coroutines.flow.FlowCollector r13 = (kotlinx.coroutines.flow.FlowCollector) r13
            o81 r1 = r10.h
            boolean r1 = r1.a(r8)
            if (r1 == 0) goto L68
            androidx.room.RoomDatabase r1 = r10.a
            r12.f = r13
            r12.e = r4
            r4 = 0
            java.lang.Object r1 = androidx.room.util.DBUtil.getCoroutineContext(r1, r4, r12)
            if (r1 != r0) goto L50
            goto L83
        L50:
            r11 = r1
            r1 = r13
            r13 = r11
        L53:
            kotlin.coroutines.CoroutineContext r13 = (kotlin.coroutines.CoroutineContext) r13
            dc r4 = new dc
            r5 = 5
            r4.<init>(r10, r2, r5)
            r12.f = r1
            r12.e = r3
            java.lang.Object r13 = defpackage.oh.b(r13, r4, r12)
            if (r13 != r0) goto L66
            goto L83
        L66:
            r6 = r1
            goto L69
        L68:
            r6 = r13
        L69:
            oj1 r4 = new oj1     // Catch: java.lang.Throwable -> L1f
            r4.<init>()     // Catch: java.lang.Throwable -> L1f
            k11 r13 = r10.i     // Catch: java.lang.Throwable -> L1f
            j52 r3 = new j52     // Catch: java.lang.Throwable -> L1f
            boolean r5 = r12.i     // Catch: java.lang.Throwable -> L1f
            java.lang.String[] r7 = r12.j     // Catch: java.lang.Throwable -> L1f
            r3.<init>(r4, r5, r6, r7, r8)     // Catch: java.lang.Throwable -> L1f
            r12.f = r2     // Catch: java.lang.Throwable -> L1f
            r12.e = r9     // Catch: java.lang.Throwable -> L1f
            qt r12 = r13.c(r3, r12)     // Catch: java.lang.Throwable -> L1f
            if (r12 != r0) goto L84
        L83:
            return r0
        L84:
            tp r12 = new tp     // Catch: java.lang.Throwable -> L1f
            r12.<init>()     // Catch: java.lang.Throwable -> L1f
            throw r12     // Catch: java.lang.Throwable -> L1f
        L8a:
            o81 r13 = r10.h
            r13.b(r8)
            throw r12
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.k52.k(java.lang.Object):java.lang.Object");
    }
}
