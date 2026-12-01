package defpackage;

import androidx.room.RoomDatabase;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ab0 implements FlowCollector {
    public final /* synthetic */ FlowCollector a;
    public final /* synthetic */ RoomDatabase b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ Function1 d;

    public ab0(FlowCollector flowCollector, RoomDatabase roomDatabase, boolean z, Function1 function1) {
        this.a = flowCollector;
        this.b = roomDatabase;
        this.c = z;
        this.d = function1;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    /* JADX WARN: Code restructure failed: missing block: B:21:0x0058, code lost:
    
        if (r6.emit(r8, r0) == r1) goto L22;
     */
    @Override // kotlinx.coroutines.flow.FlowCollector
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final java.lang.Object emit(java.lang.Object r7, kotlin.coroutines.Continuation r8) throws java.lang.Throwable {
        /*
            r6 = this;
            boolean r0 = r8 instanceof defpackage.za0
            if (r0 == 0) goto L13
            r0 = r8
            za0 r0 = (defpackage.za0) r0
            int r1 = r0.e
            r2 = -2147483648(0xffffffff80000000, float:-0.0)
            r3 = r1 & r2
            if (r3 == 0) goto L13
            int r1 = r1 - r2
            r0.e = r1
            goto L18
        L13:
            za0 r0 = new za0
            r0.<init>(r6, r8)
        L18:
            java.lang.Object r8 = r0.d
            qt r1 = defpackage.qt.COROUTINE_SUSPENDED
            int r2 = r0.e
            r3 = 0
            r4 = 2
            r5 = 1
            if (r2 == 0) goto L37
            if (r2 == r5) goto L31
            if (r2 != r4) goto L2b
            defpackage.d72.y(r8)
            goto L5b
        L2b:
            java.lang.String r6 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r6)
            return r3
        L31:
            kotlinx.coroutines.flow.FlowCollector r6 = r0.f
            defpackage.d72.y(r8)
            goto L50
        L37:
            defpackage.d72.y(r8)
            java.util.Set r7 = (java.util.Set) r7
            kotlinx.coroutines.flow.FlowCollector r7 = r6.a
            r0.f = r7
            r0.e = r5
            androidx.room.RoomDatabase r8 = r6.b
            boolean r2 = r6.c
            kotlin.jvm.functions.Function1 r6 = r6.d
            java.lang.Object r8 = androidx.room.util.DBUtil.performSuspending(r8, r5, r2, r6, r0)
            if (r8 != r1) goto L4f
            goto L5a
        L4f:
            r6 = r7
        L50:
            r0.f = r3
            r0.e = r4
            java.lang.Object r6 = r6.emit(r8, r0)
            if (r6 != r1) goto L5b
        L5a:
            return r1
        L5b:
            w82 r6 = defpackage.w82.INSTANCE
            return r6
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.ab0.emit(java.lang.Object, kotlin.coroutines.Continuation):java.lang.Object");
    }
}
