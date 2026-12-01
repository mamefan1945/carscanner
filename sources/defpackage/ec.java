package defpackage;

import android.os.SystemClock;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import java.lang.reflect.InvocationTargetException;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicLong;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ec {
    public static final String BUG_LINK = "https://issuetracker.google.com/issues/new?component=413107&template=1096568";
    public static final cc Companion = new cc();
    public SupportSQLiteOpenHelper a;
    public qs b;
    public sm0 c;
    public final Object d;
    public final long e;
    public final AtomicInteger f;
    public final AtomicLong g;
    public SupportSQLiteDatabase h;
    public boolean i;
    public rx1 j;

    public ec(long j, TimeUnit timeUnit) {
        timeUnit.getClass();
        this.d = new Object();
        this.e = timeUnit.toMillis(j);
        this.f = new AtomicInteger(0);
        this.g = new AtomicLong(SystemClock.uptimeMillis());
    }

    public final void a() {
        int iDecrementAndGet = this.f.decrementAndGet();
        if (iDecrementAndGet < 0) {
            my1.k("Unbalanced reference count.");
            return;
        }
        this.g.set(SystemClock.uptimeMillis());
        if (iDecrementAndGet == 0) {
            qs qsVar = this.b;
            Continuation continuation = null;
            if (qsVar != null) {
                this.j = oh.a(qsVar, null, null, new dc(this, continuation, (byte) 0), 3);
            } else {
                im0.v("coroutineScope");
                throw null;
            }
        }
    }

    public final Object b(Function1 function1) {
        function1.getClass();
        try {
            return function1.invoke(c());
        } finally {
            a();
        }
    }

    public final SupportSQLiteDatabase c() throws IllegalAccessException, InvocationTargetException {
        rx1 rx1Var = this.j;
        if (rx1Var != null) {
            int i = dn0.a;
            rx1Var.c(null);
        }
        this.j = null;
        this.f.incrementAndGet();
        if (this.i) {
            my1.k("Attempting to open already closed database.");
            return null;
        }
        synchronized (this.d) {
            SupportSQLiteDatabase supportSQLiteDatabase = this.h;
            if (supportSQLiteDatabase != null && supportSQLiteDatabase.isOpen()) {
                return supportSQLiteDatabase;
            }
            SupportSQLiteOpenHelper supportSQLiteOpenHelper = this.a;
            if (supportSQLiteOpenHelper == null) {
                im0.v("delegateOpenHelper");
                throw null;
            }
            SupportSQLiteDatabase supportSQLiteDatabaseY = supportSQLiteOpenHelper.y();
            this.h = supportSQLiteDatabaseY;
            return supportSQLiteDatabaseY;
        }
    }
}
