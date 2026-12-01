package androidx.window.layout.adapter.extensions;

import android.content.Context;
import androidx.core.util.Consumer;
import androidx.window.extensions.layout.WindowLayoutInfo;
import defpackage.m80;
import defpackage.r2;
import java.util.Iterator;
import java.util.LinkedHashSet;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MulticastConsumer implements Consumer<WindowLayoutInfo> {
    public final Context a;
    public androidx.window.layout.WindowLayoutInfo c;
    public final ReentrantLock b = new ReentrantLock();
    public final LinkedHashSet d = new LinkedHashSet();

    public MulticastConsumer(Context context) {
        this.a = context;
    }

    public final void a(r2 r2Var) {
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            androidx.window.layout.WindowLayoutInfo windowLayoutInfo = this.c;
            if (windowLayoutInfo != null) {
                r2Var.accept(windowLayoutInfo);
            }
            this.d.add(r2Var);
        } finally {
            reentrantLock.unlock();
        }
    }

    @Override // androidx.core.util.Consumer
    public void accept(WindowLayoutInfo windowLayoutInfo) {
        windowLayoutInfo.getClass();
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            m80 m80Var = m80.INSTANCE;
            Context context = this.a;
            m80Var.getClass();
            androidx.window.layout.WindowLayoutInfo windowLayoutInfoB = m80.b(context, windowLayoutInfo);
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
