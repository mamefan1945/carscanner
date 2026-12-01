package defpackage;

import com.google.android.gms.tasks.Task;
import java.util.ArrayDeque;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gk3 {
    public final Object a = new Object();
    public ArrayDeque b;
    public boolean c;

    public final void a(kj3 kj3Var) {
        synchronized (this.a) {
            try {
                ArrayDeque arrayDeque = this.b;
                if (arrayDeque == null) {
                    arrayDeque = new ArrayDeque();
                    this.b = arrayDeque;
                }
                arrayDeque.add(kj3Var);
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void b(Task task) {
        kj3 kj3Var;
        synchronized (this.a) {
            if (this.b != null && !this.c) {
                this.c = true;
                while (true) {
                    synchronized (this.a) {
                        try {
                            kj3Var = (kj3) this.b.poll();
                            if (kj3Var == null) {
                                this.c = false;
                                return;
                            }
                        } catch (Throwable th) {
                            throw th;
                        }
                    }
                    kj3Var.a(task);
                }
            }
        }
    }
}
