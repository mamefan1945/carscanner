package defpackage;

import android.content.Context;
import android.os.PowerManager;
import androidx.core.content.ContextCompat;
import androidx.work.Configuration;
import androidx.work.ForegroundInfo;
import androidx.work.Logger;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.foreground.ForegroundProcessor;
import androidx.work.impl.foreground.SystemForegroundDispatcher;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import androidx.work.impl.utils.WakeLocks;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import java.lang.reflect.InvocationTargetException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xd1 implements ForegroundProcessor {
    public static final String l = Logger.tagWithPrefix("Processor");
    public final Context b;
    public final Configuration c;
    public final WorkManagerTaskExecutor d;
    public final WorkDatabase e;
    public final HashMap g = new HashMap();
    public final HashMap f = new HashMap();
    public final HashSet i = new HashSet();
    public final ArrayList j = new ArrayList();
    public PowerManager.WakeLock a = null;
    public final Object k = new Object();
    public final HashMap h = new HashMap();

    public xd1(Context context, Configuration configuration, WorkManagerTaskExecutor workManagerTaskExecutor, WorkDatabase workDatabase) {
        this.b = context;
        this.c = configuration;
        this.d = workManagerTaskExecutor;
        this.e = workDatabase;
    }

    public static boolean f(String str, ei2 ei2Var, int i) throws IllegalAccessException, InvocationTargetException {
        String str2 = l;
        if (ei2Var == null) {
            Logger.get().debug(str2, "WorkerWrapper could not be found for " + str);
            return false;
        }
        ei2Var.n.t(new qh2(i));
        Logger.get().debug(str2, "WorkerWrapper interrupted for " + str);
        return true;
    }

    @Override // androidx.work.impl.foreground.ForegroundProcessor
    public final void a(String str, ForegroundInfo foregroundInfo) {
        synchronized (this.k) {
            try {
                Logger.get().info(l, "Moving WorkSpec (" + str + ") to the foreground");
                ei2 ei2Var = (ei2) this.g.remove(str);
                if (ei2Var != null) {
                    if (this.a == null) {
                        PowerManager.WakeLock wakeLockA = WakeLocks.a(this.b);
                        this.a = wakeLockA;
                        wakeLockA.acquire();
                    }
                    this.f.put(str, ei2Var);
                    ContextCompat.startForegroundService(this.b, SystemForegroundDispatcher.createStartForegroundIntent(this.b, WorkSpecKt.generationalId(ei2Var.a), foregroundInfo));
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void b(b70 b70Var) {
        synchronized (this.k) {
            this.j.add(b70Var);
        }
    }

    public final ei2 c(String str) {
        ei2 ei2Var = (ei2) this.f.remove(str);
        boolean z = ei2Var != null;
        if (!z) {
            ei2Var = (ei2) this.g.remove(str);
        }
        this.h.remove(str);
        if (z) {
            synchronized (this.k) {
                try {
                    if (this.f.isEmpty()) {
                        try {
                            this.b.startService(SystemForegroundDispatcher.createStopForegroundIntent(this.b));
                        } catch (Throwable th) {
                            Logger.get().error(l, "Unable to stop foreground service", th);
                        }
                        PowerManager.WakeLock wakeLock = this.a;
                        if (wakeLock != null) {
                            wakeLock.release();
                            this.a = null;
                        }
                    }
                } catch (Throwable th2) {
                    throw th2;
                }
            }
        }
        return ei2Var;
    }

    public final WorkSpec d(String str) {
        synchronized (this.k) {
            try {
                ei2 ei2VarE = e(str);
                if (ei2VarE == null) {
                    return null;
                }
                return ei2VarE.a;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final ei2 e(String str) {
        ei2 ei2Var = (ei2) this.f.get(str);
        return ei2Var == null ? (ei2) this.g.get(str) : ei2Var;
    }

    public final boolean g(String str) {
        boolean z;
        synchronized (this.k) {
            z = e(str) != null;
        }
        return z;
    }

    public final void h(b70 b70Var) {
        synchronized (this.k) {
            this.j.remove(b70Var);
        }
    }

    public final boolean i(sx1 sx1Var, int i) {
        String workSpecId = sx1Var.a.getWorkSpecId();
        synchronized (this.k) {
            try {
                if (this.f.get(workSpecId) == null) {
                    Set set = (Set) this.h.get(workSpecId);
                    if (set != null && set.contains(sx1Var)) {
                        return f(workSpecId, c(workSpecId), i);
                    }
                    return false;
                }
                Logger.get().debug(l, "Ignored stopWork. WorkerWrapper " + workSpecId + " is in foreground");
                return false;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
