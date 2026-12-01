package defpackage;

import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oc implements SupportSQLiteOpenHelper, xx {
    public final SupportSQLiteOpenHelper a;
    public final ec b;
    public final jc c;

    public oc(SupportSQLiteOpenHelper supportSQLiteOpenHelper, ec ecVar) {
        supportSQLiteOpenHelper.getClass();
        this.a = supportSQLiteOpenHelper;
        this.b = ecVar;
        this.c = new jc(ecVar);
        if (supportSQLiteOpenHelper instanceof oc) {
            jj1.h("Failed requirement.");
            throw null;
        }
        ecVar.a = supportSQLiteOpenHelper;
    }

    @Override // defpackage.xx
    public final SupportSQLiteOpenHelper a() {
        return this.a;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        this.c.close();
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final String getDatabaseName() {
        return this.a.getDatabaseName();
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final void setWriteAheadLoggingEnabled(boolean z) {
        this.a.setWriteAheadLoggingEnabled(z);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase x() {
        jc jcVar = this.c;
        ec ecVar = jcVar.a;
        try {
            ecVar.c().getClass();
            return jcVar;
        } finally {
            ecVar.a();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase y() {
        jc jcVar = this.c;
        ec ecVar = jcVar.a;
        try {
            ecVar.c().getClass();
            return jcVar;
        } finally {
            ecVar.a();
        }
    }
}
