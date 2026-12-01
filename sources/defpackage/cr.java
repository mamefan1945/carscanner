package defpackage;

import androidx.sqlite.SQLiteStatement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cr implements SQLiteStatement {
    public final SQLiteStatement a;

    public cr(SQLiteStatement sQLiteStatement) {
        this.a = sQLiteStatement;
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindBlob */
    public final void mo6bindBlob(int i, byte[] bArr) {
        bArr.getClass();
        this.a.mo6bindBlob(i, bArr);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindDouble */
    public final void mo7bindDouble(int i, double d) {
        this.a.mo7bindDouble(i, d);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindLong */
    public final void mo8bindLong(int i, long j) {
        this.a.mo8bindLong(i, j);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindNull */
    public final void mo9bindNull(int i) {
        this.a.mo9bindNull(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindText */
    public final void mo10bindText(int i, String str) {
        str.getClass();
        this.a.mo10bindText(i, str);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: clearBindings */
    public final void mo11clearBindings() {
        this.a.mo11clearBindings();
    }

    @Override // java.lang.AutoCloseable
    public final void close() {
        SQLiteStatement sQLiteStatement = this.a;
        sQLiteStatement.reset();
        sQLiteStatement.mo11clearBindings();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final byte[] getBlob(int i) {
        return this.a.getBlob(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final int getColumnCount() {
        return this.a.getColumnCount();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getColumnName(int i) {
        return this.a.getColumnName(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final long getLong(int i) {
        return this.a.getLong(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getText(int i) {
        return this.a.getText(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean isNull(int i) {
        return this.a.isNull(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final void reset() {
        this.a.reset();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean s() {
        return this.a.s();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean step() {
        return this.a.step();
    }
}
