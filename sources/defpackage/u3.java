package defpackage;

import android.app.Activity;
import android.graphics.Rect;
import android.util.ArrayMap;
import androidx.window.WindowSdkExtensions;
import androidx.window.extensions.core.util.function.Consumer;
import androidx.window.extensions.embedding.ActivityEmbeddingComponent;
import androidx.window.extensions.embedding.EmbeddedActivityWindowInfo;
import androidx.window.reflection.Consumer2;
import java.util.Iterator;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u3 {
    public final ActivityEmbeddingComponent a;
    public final Consumer c;
    public final ReentrantLock b = new ReentrantLock();
    public final ArrayMap d = new ArrayMap();

    public u3(ActivityEmbeddingComponent activityEmbeddingComponent) {
        this.a = activityEmbeddingComponent;
        WindowSdkExtensions.Companion.getInstance().a(6);
        this.c = new Consumer2() { // from class: s3
            @Override // androidx.window.reflection.Consumer2
            public final void accept(Object obj) {
                u3 u3Var = this.a;
                EmbeddedActivityWindowInfo embeddedActivityWindowInfo = (EmbeddedActivityWindowInfo) obj;
                embeddedActivityWindowInfo.getClass();
                ReentrantLock reentrantLock = u3Var.b;
                reentrantLock.lock();
                try {
                    Iterator it = u3Var.d.values().iterator();
                    while (it.hasNext()) {
                        ((t3) it.next()).a(embeddedActivityWindowInfo);
                    }
                    reentrantLock.unlock();
                } catch (Throwable th) {
                    reentrantLock.unlock();
                    throw th;
                }
            }
        };
    }

    public static androidx.window.embedding.EmbeddedActivityWindowInfo c(EmbeddedActivityWindowInfo embeddedActivityWindowInfo) {
        Rect rect = new Rect(embeddedActivityWindowInfo.getTaskBounds());
        Rect rect2 = new Rect(embeddedActivityWindowInfo.getActivityStackBounds());
        rect2.offset(-rect.left, -rect.top);
        return new androidx.window.embedding.EmbeddedActivityWindowInfo(embeddedActivityWindowInfo.isEmbedded(), rect, rect2);
    }

    public final void a(Activity activity, r2 r2Var) {
        ArrayMap arrayMap = this.d;
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            if (arrayMap.isEmpty()) {
                this.a.setEmbeddedActivityWindowInfoCallback(new wa((byte) 2), this.c);
            }
            t3 t3Var = new t3(this, activity, r2Var);
            arrayMap.put(r2Var, t3Var);
            EmbeddedActivityWindowInfo embeddedActivityWindowInfo = this.a.getEmbeddedActivityWindowInfo(activity);
            if (embeddedActivityWindowInfo != null) {
                t3Var.a(embeddedActivityWindowInfo);
            }
        } finally {
            reentrantLock.unlock();
        }
    }

    public final void b(r2 r2Var) {
        ArrayMap arrayMap = this.d;
        ReentrantLock reentrantLock = this.b;
        reentrantLock.lock();
        try {
            if (arrayMap.remove(r2Var) == null) {
                return;
            }
            if (arrayMap.isEmpty()) {
                this.a.clearEmbeddedActivityWindowInfoCallback();
            }
        } finally {
            reentrantLock.unlock();
        }
    }
}
