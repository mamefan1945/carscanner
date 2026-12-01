package defpackage;

import com.bumptech.glide.util.Util;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f11 {
    public static final Queue d = Util.createQueue(0);
    public int a;
    public int b;
    public Object c;

    public static f11 a(int i, int i2, Object obj) {
        f11 f11Var;
        Queue queue = d;
        synchronized (queue) {
            f11Var = (f11) queue.poll();
        }
        if (f11Var == null) {
            f11Var = new f11();
        }
        f11Var.c = obj;
        f11Var.b = i;
        f11Var.a = i2;
        return f11Var;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof f11) {
            f11 f11Var = (f11) obj;
            if (this.b == f11Var.b && this.a == f11Var.a && this.c.equals(f11Var.c)) {
                return true;
            }
        }
        return false;
    }

    public final int hashCode() {
        return this.c.hashCode() + (((this.a * 31) + this.b) * 31);
    }
}
