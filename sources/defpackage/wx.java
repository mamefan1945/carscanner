package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.e;
import kotlin.coroutines.g;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class wx {
    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final qt a(ss ssVar) {
        vx vxVar;
        if (ssVar instanceof vx) {
            vxVar = (vx) ssVar;
            int i = vxVar.e;
            if ((i & Integer.MIN_VALUE) != 0) {
                vxVar.e = i - Integer.MIN_VALUE;
            } else {
                vxVar = new vx(ssVar);
            }
        } else {
            vxVar = new vx(ssVar);
        }
        Object obj = vxVar.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = vxVar.e;
        if (i2 == 0) {
            d72.y(obj);
            vxVar.e = 1;
            gj gjVar = new gj(1, pl0.v(vxVar));
            gjVar.v();
            if (gjVar.u() == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        throw new tp();
    }

    public static final Object b(long j, b02 b02Var) {
        if (j <= 0) {
            return w82.INSTANCE;
        }
        gj gjVar = new gj(1, pl0.v(b02Var));
        gjVar.v();
        if (j < hu0.MAX_VALUE) {
            c(gjVar.b).scheduleResumeAfterDelay(j, gjVar);
        }
        Object objU = gjVar.u();
        return objU == qt.COROUTINE_SUSPENDED ? objU : w82.INSTANCE;
    }

    public static final ux c(CoroutineContext coroutineContext) {
        g gVar = coroutineContext.get(e.Key);
        ux uxVar = gVar instanceof ux ? (ux) gVar : null;
        return uxVar == null ? ww.a : uxVar;
    }
}
