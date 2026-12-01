package defpackage;

import android.content.Context;
import androidx.core.util.Consumer;
import androidx.window.layout.WindowLayoutInfo;
import androidx.window.reflection.Consumer2;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h21 implements Consumer, Consumer2 {
    public final Context a;
    public WindowLayoutInfo c;
    public final ReentrantLock b = new ReentrantLock();
    public final LinkedHashSet d = new LinkedHashSet();

    public h21(Context context) {
        this.a = context;
    }

    public final void a(r2 r2Var) {
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            WindowLayoutInfo windowLayoutInfo = this.c;
            if (windowLayoutInfo != null) {
                r2Var.accept(windowLayoutInfo);
            }
            this.d.add(r2Var);
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.core.util.Consumer
    public final void accept(Object obj) {
        androidx.window.extensions.layout.WindowLayoutInfo windowLayoutInfo = (androidx.window.extensions.layout.WindowLayoutInfo) obj;
        windowLayoutInfo.getClass();
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            m80 m80Var = m80.INSTANCE;
            Context context = this.a;
            m80Var.getClass();
            WindowLayoutInfo windowLayoutInfoB = m80.b(context, windowLayoutInfo);
            this.c = windowLayoutInfoB;
            Iterator it = this.d.iterator();
            while (it.hasNext()) {
                ((Consumer) it.next()).accept(windowLayoutInfoB);
            }
            reentrantLock.unlock();
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }
}
