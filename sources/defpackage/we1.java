package defpackage;

import android.content.ContentValues;
import android.database.Cursor;
import android.os.CancellationSignal;
import androidx.room.RoomDatabase;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.sqlite.db.SupportSQLiteStatement;
import java.io.IOException;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class we1 implements SupportSQLiteDatabase {
    public final SupportSQLiteDatabase a;
    public final qs b;
    public final RoomDatabase.QueryCallback c;

    public we1(SupportSQLiteDatabase supportSQLiteDatabase, qs qsVar, RoomDatabase.QueryCallback queryCallback) {
        supportSQLiteDatabase.getClass();
        queryCallback.getClass();
        this.a = supportSQLiteDatabase;
        this.b = qsVar;
        this.c = queryCallback;
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void A() {
        oh.a(this.b, null, null, new pe1(this, null), 3);
        this.a.A();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor B(SupportSQLiteQuery supportSQLiteQuery) {
        se0 se0Var = new se0();
        supportSQLiteQuery.bindTo(se0Var);
        oh.a(this.b, null, null, new te1(this, supportSQLiteQuery, se0Var, null), 3);
        return this.a.B(supportSQLiteQuery);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean C() {
        return this.a.C();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final int D(ContentValues contentValues, Object[] objArr) {
        return this.a.D(contentValues, objArr);
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() throws IOException {
        this.a.close();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void d() {
        oh.a(this.b, null, null, new ne1(this, null), 3);
        this.a.d();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final List e() {
        return this.a.e();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void f(int i) {
        this.a.f(i);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void g() {
        this.a.g();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final String getPath() {
        return this.a.getPath();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void h(String str) {
        str.getClass();
        oh.a(this.b, null, null, new qe1(this, str, null), 3);
        this.a.h(str);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean inTransaction() {
        return this.a.inTransaction();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean isOpen() {
        return this.a.isOpen();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final SupportSQLiteStatement k(String str) {
        return new cf1(this.a.k(str), str, this.b, this.c);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void n() {
        this.a.n();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor o(SupportSQLiteQuery supportSQLiteQuery, CancellationSignal cancellationSignal) {
        se0 se0Var = new se0();
        supportSQLiteQuery.bindTo(se0Var);
        oh.a(this.b, null, null, new ue1(this, supportSQLiteQuery, se0Var, null), 3);
        return this.a.B(supportSQLiteQuery);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final boolean r() {
        return this.a.r();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void t(Object[] objArr) {
        oh.a(this.b, null, null, new re1(this, nb.J(objArr), null), 3);
        this.a.t(objArr);
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void u() {
        oh.a(this.b, null, null, new ve1(this, null), 3);
        this.a.u();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final void v() {
        oh.a(this.b, null, null, new oe1(this, null), 3);
        this.a.v();
    }

    @Override // androidx.sqlite.db.SupportSQLiteDatabase
    public final Cursor z(String str) {
        oh.a(this.b, null, null, new se1(this, str, null), 3);
        return this.a.z(str);
    }
}
