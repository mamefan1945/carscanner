package defpackage;

import java.lang.reflect.InvocationTargetException;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w22 extends er1 implements Runnable {
    public final long time;

    /* JADX WARN: Illegal instructions before constructor call */
    public w22(long j, tb1 tb1Var) {
        CoroutineContext coroutineContext = tb1Var.b;
        coroutineContext.getClass();
        super(tb1Var, coroutineContext);
        this.time = j;
    }

    @Override // defpackage.k, defpackage.pn0
    public final String O() {
        return super.O() + "(timeMillis=" + this.time + ')';
    }

    @Override // java.lang.Runnable
    public final void run() throws IllegalAccessException, InvocationTargetException {
        CoroutineContext coroutineContext = this.c;
        wx.c(coroutineContext);
        String str = ((jt) coroutineContext.get(jt.Key)) != null ? "Room Invalidation Tracker Refresh" : null;
        String string = "Timed out waiting for " + this.time + " ms";
        if (str != null) {
            StringBuilder sbV = b2.v("Coroutine \"", str, "\" ");
            if (string.length() > 0) {
                string = Character.toLowerCase(string.charAt(0)) + string.substring(1);
            }
            sbV.append(string);
            string = sbV.toString();
        }
        t(new v22(string, this));
    }
}
