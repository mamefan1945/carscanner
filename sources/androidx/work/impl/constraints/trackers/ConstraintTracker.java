package androidx.work.impl.constraints.trackers;

import android.content.Context;
import androidx.work.Logger;
import androidx.work.impl.constraints.ConstraintListener;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import defpackage.e8;
import defpackage.uo;
import java.util.LinkedHashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ConstraintTracker<T> {
    public final TaskExecutor a;
    public final Context b;
    public final Object c;
    public final LinkedHashSet d;
    public Object e;

    public ConstraintTracker(Context context, TaskExecutor taskExecutor) {
        context.getClass();
        taskExecutor.getClass();
        this.a = taskExecutor;
        Context applicationContext = context.getApplicationContext();
        applicationContext.getClass();
        this.b = applicationContext;
        this.c = new Object();
        this.d = new LinkedHashSet();
    }

    public final void addListener(ConstraintListener<T> constraintListener) {
        constraintListener.getClass();
        synchronized (this.c) {
            try {
                if (this.d.add(constraintListener)) {
                    if (this.d.size() == 1) {
                        this.e = readSystemState();
                        Logger.get().debug(ConstraintTrackerKt.a, getClass().getSimpleName() + ": initial state = " + this.e);
                        startTracking();
                    }
                    constraintListener.a(this.e);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final Context getAppContext() {
        return this.b;
    }

    public final T getState() {
        T t = (T) this.e;
        return t == null ? readSystemState() : t;
    }

    public abstract T readSystemState();

    public final void removeListener(ConstraintListener<T> constraintListener) {
        constraintListener.getClass();
        synchronized (this.c) {
            if (this.d.remove(constraintListener) && this.d.isEmpty()) {
                stopTracking();
            }
        }
    }

    public final void setState(T t) {
        synchronized (this.c) {
            Object obj = this.e;
            if (obj == null || !obj.equals(t)) {
                this.e = t;
                this.a.getMainThreadExecutor().execute(new e8((Object) uo.X(this.d), (Object) this, (byte) 5));
            }
        }
    }

    public abstract void startTracking();

    public abstract void stopTracking();
}
