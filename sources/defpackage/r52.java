package defpackage;

import androidx.room.TransactionScope;
import androidx.room.Transactor;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r52 extends b02 implements Function2 {
    public n81[] e;
    public s52 f;
    public Transactor g;
    public int h;
    public int i;
    public int j;
    public byte k;
    public final /* synthetic */ n81[] l;
    public final /* synthetic */ s52 m;
    public final /* synthetic */ Transactor n;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public r52(n81[] n81VarArr, s52 s52Var, Transactor transactor, Continuation continuation) {
        super(2, continuation);
        this.l = n81VarArr;
        this.m = s52Var;
        this.n = transactor;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new r52(this.l, this.m, this.n, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((r52) e((TransactionScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0033  */
    /* JADX WARN: Code duplicated, block: B:26:0x0079  */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:26:0x0079 -> B:27:0x007a). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    @Override // defpackage.je
    public final java.lang.Object k(java.lang.Object r12) {
        /*
            r11 = this;
            qt r0 = defpackage.qt.COROUTINE_SUSPENDED
            byte r1 = r11.k
            r2 = 2
            r3 = 1
            if (r1 == 0) goto L23
            if (r1 == r3) goto Lc
            if (r1 != r2) goto L1c
        Lc:
            int r1 = r11.j
            int r4 = r11.i
            int r5 = r11.h
            androidx.room.Transactor r6 = r11.g
            s52 r7 = r11.f
            n81[] r8 = r11.e
            defpackage.d72.y(r12)
            goto L5c
        L1c:
            java.lang.String r11 = "call to 'resume' before 'invoke' with coroutine"
            defpackage.my1.k(r11)
            r11 = 0
            return r11
        L23:
            defpackage.d72.y(r12)
            n81[] r12 = r11.l
            int r1 = r12.length
            r4 = 0
            s52 r5 = r11.m
            androidx.room.Transactor r6 = r11.n
            r8 = r12
            r12 = r4
            r7 = r5
        L31:
            if (r4 >= r1) goto L7c
            r5 = r8[r4]
            int r9 = r12 + 1
            int[] r10 = defpackage.q52.$EnumSwitchMapping$0
            int r5 = r5.ordinal()
            r5 = r10[r5]
            if (r5 == r3) goto L79
            if (r5 == r2) goto L64
            r10 = 3
            if (r5 != r10) goto L5e
            r11.e = r8
            r11.f = r7
            r11.g = r6
            r11.h = r9
            r11.i = r4
            r11.j = r1
            r11.k = r2
            java.lang.Object r12 = r7.f(r6, r12, r11)
            if (r12 != r0) goto L5b
            goto L78
        L5b:
            r5 = r9
        L5c:
            r12 = r5
            goto L7a
        L5e:
            tp r11 = new tp
            r11.<init>()
            throw r11
        L64:
            r11.e = r8
            r11.f = r7
            r11.g = r6
            r11.h = r9
            r11.i = r4
            r11.j = r1
            r11.k = r3
            java.lang.Object r12 = r7.e(r6, r12, r11)
            if (r12 != r0) goto L5b
        L78:
            return r0
        L79:
            r12 = r9
        L7a:
            int r4 = r4 + r3
            goto L31
        L7c:
            w82 r11 = defpackage.w82.INSTANCE
            return r11
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.r52.k(java.lang.Object):java.lang.Object");
    }
}
