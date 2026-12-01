package defpackage;

import androidx.sqlite.SQLiteStatement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vv0 implements SQLiteStatement {
    public final SQLiteStatement a;
    public final int[] b;
    public final kv0 c;

    public vv0(SQLiteStatement sQLiteStatement, String[] strArr, int[] iArr) {
        this.a = sQLiteStatement;
        this.b = iArr;
        if (strArr.length != iArr.length) {
            jj1.h("Expected columnNames.size == mapping.size");
            throw null;
        }
        kv0 kv0Var = new kv0();
        int length = strArr.length;
        int i = 0;
        int i2 = 0;
        while (i < length) {
            kv0Var.put(strArr[i], Integer.valueOf(this.b[i2]));
            i++;
            i2++;
        }
        int columnCount = this.a.getColumnCount();
        for (int i3 = 0; i3 < columnCount; i3++) {
            if (!kv0Var.containsKey(this.a.getColumnName(i3))) {
                kv0Var.put(this.a.getColumnName(i3), Integer.valueOf(i3));
            }
        }
        this.c = kv0Var.b();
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
    public final void close() throws Exception {
        this.a.close();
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
