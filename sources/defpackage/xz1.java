package defpackage;

import android.database.Cursor;
import androidx.sqlite.db.SupportSQLiteDatabase;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xz1 extends zz1 {
    public static final wz1 Companion = new wz1();
    public int[] d;
    public long[] e;
    public double[] f;
    public String[] g;
    public byte[][] h;
    public Cursor i;

    public xz1(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        super(supportSQLiteDatabase, str);
        this.d = new int[0];
        this.e = new long[0];
        this.f = new double[0];
        this.g = new String[0];
        this.h = new byte[0][];
    }

    public static void l(Cursor cursor, int i) {
        if (i < 0 || i >= cursor.getColumnCount()) {
            throw b2.h(25, "column index out of range");
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindBlob */
    public final void mo6bindBlob(int i, byte[] bArr) {
        bArr.getClass();
        a();
        c(4, i);
        this.d[i] = 4;
        this.h[i] = bArr;
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindDouble */
    public final void mo7bindDouble(int i, double d) {
        a();
        c(2, i);
        this.d[i] = 2;
        this.f[i] = d;
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindLong */
    public final void mo8bindLong(int i, long j) {
        a();
        c(1, i);
        this.d[i] = 1;
        this.e[i] = j;
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindNull */
    public final void mo9bindNull(int i) {
        a();
        c(5, i);
        this.d[i] = 5;
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindText */
    public final void mo10bindText(int i, String str) {
        str.getClass();
        a();
        c(3, i);
        this.d[i] = 3;
        this.g[i] = str;
    }

    public final void c(int i, int i2) {
        int i3 = i2 + 1;
        int[] iArr = this.d;
        if (iArr.length < i3) {
            this.d = Arrays.copyOf(iArr, i3);
        }
        if (i == 1) {
            long[] jArr = this.e;
            if (jArr.length < i3) {
                this.e = Arrays.copyOf(jArr, i3);
                return;
            }
            return;
        }
        if (i == 2) {
            double[] dArr = this.f;
            if (dArr.length < i3) {
                this.f = Arrays.copyOf(dArr, i3);
                return;
            }
            return;
        }
        if (i == 3) {
            String[] strArr = this.g;
            if (strArr.length < i3) {
                this.g = (String[]) Arrays.copyOf(strArr, i3);
                return;
            }
            return;
        }
        if (i != 4) {
            return;
        }
        byte[][] bArr = this.h;
        if (bArr.length < i3) {
            this.h = (byte[][]) Arrays.copyOf(bArr, i3);
        }
    }

    @Override // defpackage.zz1, androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: clearBindings */
    public final void mo11clearBindings() {
        a();
        this.d = new int[0];
        this.e = new long[0];
        this.f = new double[0];
        this.g = new String[0];
        this.h = new byte[0][];
    }

    @Override // java.lang.AutoCloseable
    public final void close() {
        if (!this.c) {
            mo11clearBindings();
            reset();
        }
        this.c = true;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final byte[] getBlob(int i) {
        a();
        Cursor cursorM = m();
        l(cursorM, i);
        byte[] blob = cursorM.getBlob(i);
        blob.getClass();
        return blob;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final int getColumnCount() {
        a();
        i();
        Cursor cursor = this.i;
        if (cursor != null) {
            return cursor.getColumnCount();
        }
        return 0;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getColumnName(int i) {
        a();
        i();
        Cursor cursor = this.i;
        if (cursor == null) {
            my1.k("Required value was null.");
            return null;
        }
        l(cursor, i);
        String columnName = cursor.getColumnName(i);
        columnName.getClass();
        return columnName;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final long getLong(int i) {
        a();
        Cursor cursorM = m();
        l(cursorM, i);
        return cursorM.getLong(i);
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getText(int i) {
        a();
        Cursor cursorM = m();
        l(cursorM, i);
        String string = cursorM.getString(i);
        string.getClass();
        return string;
    }

    public final void i() {
        if (this.i == null) {
            this.i = this.a.B(new k11(this, (byte) 8));
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean isNull(int i) {
        a();
        Cursor cursorM = m();
        l(cursorM, i);
        return cursorM.isNull(i);
    }

    public final Cursor m() {
        Cursor cursor = this.i;
        if (cursor != null) {
            return cursor;
        }
        throw b2.h(21, "no row");
    }

    @Override // defpackage.zz1, androidx.sqlite.SQLiteStatement
    public final void reset() {
        a();
        Cursor cursor = this.i;
        if (cursor != null) {
            cursor.close();
        }
        this.i = null;
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean step() {
        a();
        i();
        Cursor cursor = this.i;
        if (cursor != null) {
            return cursor.moveToNext();
        }
        my1.k("Required value was null.");
        return false;
    }
}
