package defpackage;

import android.content.Context;
import androidx.window.extensions.layout.WindowLayoutComponent;
import java.util.LinkedHashMap;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class j80 extends i80 {
    public final ReentrantLock g;
    public final LinkedHashMap h;
    public final LinkedHashMap i;

    public j80(WindowLayoutComponent windowLayoutComponent, hs hsVar) {
        super(windowLayoutComponent, hsVar);
        this.g = new ReentrantLock();
        this.h = new LinkedHashMap();
        this.i = new LinkedHashMap();
    }

    @Override // defpackage.i80, defpackage.we2
    public final void a(r2 r2Var) {
        LinkedHashMap linkedHashMap = this.h;
        LinkedHashMap linkedHashMap2 = this.i;
        ReentrantLock reentrantLock = this.g;
        reentrantLock.lock();
        try {
            Context context = (Context) linkedHashMap2.get(r2Var);
            if (context == null) {
                reentrantLock.unlock();
                return;
            }
            h21 h21Var = (h21) linkedHashMap.get(context);
            if (h21Var == null) {
                reentrantLock.unlock();
                return;
            }
            ReentrantLock reentrantLock2 = h21Var.b;
            reentrantLock2.lock();
            try {
                h21Var.d.remove(r2Var);
                reentrantLock2.unlock();
                linkedHashMap2.remove(r2Var);
                if (h21Var.d.isEmpty()) {
                    linkedHashMap.remove(context);
                    this.a.removeWindowLayoutInfoListener(h21Var);
                }
                reentrantLock.unlock();
            } catch (Throwable th) {
                reentrantLock2.unlock();
                throw th;
            }
        } catch (Throwable th2) {
            reentrantLock.unlock();
            throw th2;
        }
    }

    @Override // defpackage.i80, defpackage.we2
    public final void b(Context context, wa waVar, r2 r2Var) {
        w82 w82Var;
        LinkedHashMap linkedHashMap = this.h;
        ReentrantLock reentrantLock = this.g;
        reentrantLock.lock();
        try {
            h21 h21Var = (h21) linkedHashMap.get(context);
            LinkedHashMap linkedHashMap2 = this.i;
            if (h21Var != null) {
                h21Var.a(r2Var);
                linkedHashMap2.put(r2Var, context);
                w82Var = w82.INSTANCE;
            } else {
                w82Var = null;
            }
            if (w82Var == null) {
                h21 h21Var2 = new h21(context);
                linkedHashMap.put(context, h21Var2);
                linkedHashMap2.put(r2Var, context);
                h21Var2.a(r2Var);
                this.a.addWindowLayoutInfoListener(context, h21Var2);
            }
        } finally {
            reentrantLock.unlock();
        }
    }
}
