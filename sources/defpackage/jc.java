package defpackage;

import android.content.ContentValues;
import android.database.Cursor;
import android.os.CancellationSignal;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.sqlite.db.SupportSQLiteStatement;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jc implements SupportSQLiteDatabase {
    public final ec a;

    public jc(ec ecVar) {
        this.a = ecVar;
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void A() {
        ec ecVar = this.a;
        try {
            SupportSQLiteDatabase supportSQLiteDatabase = ecVar.h;
            supportSQLiteDatabase.getClass();
            supportSQLiteDatabase.A();
        } finally {
            ecVar.a();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor B(SupportSQLiteQuery supportSQLiteQuery) {
        ec ecVar = this.a;
        try {
            return new nc(ecVar.c().B(supportSQLiteQuery), ecVar);
        } catch (Throwable th) {
            ecVar.a();
            throw th;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean C() {
        return ((Boolean) this.a.b(hc.INSTANCE)).booleanValue();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final int D(ContentValues contentValues, Object[] objArr) {
        ec ecVar = this.a;
        try {
            SupportSQLiteDatabase supportSQLiteDatabaseC = ecVar.c();
            supportSQLiteDatabaseC.getClass();
            return supportSQLiteDatabaseC.D(contentValues, objArr);
        } finally {
            ecVar.a();
        }
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        ec ecVar = this.a;
        synchronized (ecVar.d) {
            try {
                ecVar.i = true;
                rx1 rx1Var = ecVar.j;
                if (rx1Var != null) {
                    int i = dn0.a;
                    rx1Var.c(null);
                }
                ecVar.j = null;
                SupportSQLiteDatabase supportSQLiteDatabase = ecVar.h;
                if (supportSQLiteDatabase != null) {
                    supportSQLiteDatabase.close();
                }
                ecVar.h = null;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void d() {
        ec ecVar = this.a;
        try {
            ecVar.c().d();
        } catch (Throwable th) {
            ecVar.a();
            throw th;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final List e() {
        return (List) this.a.b(fc.INSTANCE);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void f(int i) {
        ec ecVar = this.a;
        try {
            SupportSQLiteDatabase supportSQLiteDatabaseC = ecVar.c();
            supportSQLiteDatabaseC.getClass();
            supportSQLiteDatabaseC.f(i);
        } finally {
            ecVar.a();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void g() {
        throw new UnsupportedOperationException("Enable/disable write ahead logging on the OpenHelper instead of on the database directly.");
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final String getPath() {
        return (String) this.a.b(ic.INSTANCE);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void h(String str) {
        str.getClass();
        ec ecVar = this.a;
        try {
            SupportSQLiteDatabase supportSQLiteDatabaseC = ecVar.c();
            supportSQLiteDatabaseC.getClass();
            supportSQLiteDatabaseC.h(str);
        } finally {
            ecVar.a();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean inTransaction() {
        ec ecVar = this.a;
        if (ecVar.h == null) {
            return false;
        }
        return ((Boolean) ecVar.b(gc.INSTANCE)).booleanValue();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean isOpen() {
        return !this.a.i;
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final SupportSQLiteStatement k(String str) {
        return new mc(str, this.a);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void n() {
        d();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor o(SupportSQLiteQuery supportSQLiteQuery, CancellationSignal cancellationSignal) {
        ec ecVar = this.a;
        try {
            return new nc(ecVar.c().o(supportSQLiteQuery, cancellationSignal), ecVar);
        } catch (Throwable th) {
            ecVar.a();
            throw th;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean r() {
        throw new UnsupportedOperationException("Enable/disable write ahead logging on the OpenHelper instead of on the database directly.");
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void t(Object[] objArr) {
        ec ecVar = this.a;
        try {
            SupportSQLiteDatabase supportSQLiteDatabaseC = ecVar.c();
            supportSQLiteDatabaseC.getClass();
            supportSQLiteDatabaseC.t(objArr);
        } finally {
            ecVar.a();
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void u() {
        SupportSQLiteDatabase supportSQLiteDatabase = this.a.h;
        supportSQLiteDatabase.getClass();
        supportSQLiteDatabase.u();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void v() {
        ec ecVar = this.a;
        try {
            ecVar.c().v();
        } catch (Throwable th) {
            ecVar.a();
            throw th;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor z(String str) {
        ec ecVar = this.a;
        try {
            return new nc(ecVar.c().z(str), ecVar);
        } catch (Throwable th) {
            ecVar.a();
            throw th;
        }
    }
}
