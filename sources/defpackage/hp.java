package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class hp extends b02 implements Function2 {
    public Object[] e;
    public el f;
    public byte[] g;
    public int h;
    public int i;
    public int j;
    public byte k;
    public /* synthetic */ Object l;
    public final /* synthetic */ Flow[] m;
    public final /* synthetic */ kg2 n;
    public final /* synthetic */ lg2 o;
    public final /* synthetic */ FlowCollector p;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hp(Flow[] flowArr, kg2 kg2Var, lg2 lg2Var, FlowCollector flowCollector, Continuation continuation) {
        super(2, continuation);
        this.m = flowArr;
        this.n = kg2Var;
        this.o = lg2Var;
        this.p = flowCollector;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        hp hpVar = new hp(this.m, this.n, this.o, this.p, continuation);
        hpVar.l = obj;
        return hpVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((hp) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:34:0x00aa  */
    /* JADX WARN: Code duplicated, block: B:37:0x00b0  */
    /* JADX WARN: Code duplicated, block: B:40:0x00bc  */
    /* JADX WARN: Code duplicated, block: B:43:0x00c1 A[DONT_INVERT, EDGE_INSN: B:43:0x00c1->B:21:0x0078 BREAK  A[LOOP:0: B:32:0x009e->B:49:?]] */
    /* JADX WARN: Code duplicated, block: B:44:0x00c3  */
    /* JADX WARN: Code duplicated, block: B:48:0x00c1 A[SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:49:? A[LOOP:0: B:32:0x009e->B:49:?, LOOP_END, SYNTHETIC] */
    /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:45:0x00e7 -> B:21:0x0078). Please report as a decompilation issue!!! */
    /*  JADX ERROR: JadxOverflowException in pass: RegionMakerVisitor
        jadx.core.utils.exceptions.JadxOverflowException: Regions stack size limit reached
        	at jadx.core.utils.ErrorsCounter.addError(ErrorsCounter.java:59)
        	at jadx.core.utils.ErrorsCounter.error(ErrorsCounter.java:31)
        	at jadx.core.dex.attributes.nodes.NotificationAttrNode.addError(NotificationAttrNode.java:19)
        */
    @Override // defpackage.je
    public final java.lang.Object k(java.lang.Object r19) {
        /*
            Method dump skipped, instruction units count: 234
            To view this dump change 'Code comments level' option to 'DEBUG'
        */
        throw new UnsupportedOperationException("Method not decompiled: defpackage.hp.k(java.lang.Object):java.lang.Object");
    }
}
