package defpackage;

import androidx.room.concurrent.ThreadLocal_jvmAndroidKt;
import androidx.sqlite.SQLiteStatement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vb1 implements SQLiteStatement {
    public final SQLiteStatement a;
    public final long b;
    public final /* synthetic */ dc1 c;

    public vb1(dc1 dc1Var, SQLiteStatement sQLiteStatement) {
        sQLiteStatement.getClass();
        this.c = dc1Var;
        this.a = sQLiteStatement;
        this.b = ThreadLocal_jvmAndroidKt.a();
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindBlob */
    public final void mo6bindBlob(int i, byte[] bArr) {
        bArr.getClass();
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo6bindBlob(i, bArr);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindDouble */
    public final void mo7bindDouble(int i, double d) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo7bindDouble(i, d);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindLong */
    public final void mo8bindLong(int i, long j) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo8bindLong(i, j);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindNull */
    public final void mo9bindNull(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo9bindNull(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindText */
    public final void mo10bindText(int i, String str) {
        str.getClass();
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo10bindText(i, str);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: clearBindings */
    public final void mo11clearBindings() {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.mo11clearBindings();
    }

    @Override // java.lang.AutoCloseable
    public final void close() throws Exception {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.close();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final byte[] getBlob(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.getBlob(i);
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final int getColumnCount() {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.getColumnCount();
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getColumnName(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.getColumnName(i);
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final long getLong(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.getLong(i);
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getText(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.getText(i);
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean isNull(int i) {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.isNull(i);
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final void reset() {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b != ThreadLocal_jvmAndroidKt.a()) {
            throw b2.h(21, "Attempted to use statement on a different thread");
        }
        this.a.reset();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean s() {
        return getLong(0) != 0;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean step() {
        if (this.c.e) {
            throw b2.h(21, "Statement is recycled");
        }
        if (this.b == ThreadLocal_jvmAndroidKt.a()) {
            return this.a.step();
        }
        throw b2.h(21, "Attempted to use statement on a different thread");
    }
}
