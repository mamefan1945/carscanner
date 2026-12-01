package defpackage;

import androidx.sqlite.db.SupportSQLiteStatement;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mc implements SupportSQLiteStatement {
    public static final lc Companion = new lc();
    public final String a;
    public final ec b;
    public int[] c = new int[0];
    public long[] d = new long[0];
    public double[] e = new double[0];
    public String[] f = new String[0];
    public byte[][] g = new byte[0][];

    public mc(String str, ec ecVar) {
        this.a = str;
        this.b = ecVar;
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final long E() {
        return ((Number) this.b.b(new kc(this, new v2((byte) 2), (byte) 0))).longValue();
    }

    public final void a(int i, int i2) {
        int i3 = i2 + 1;
        int[] iArr = this.c;
        if (iArr.length < i3) {
            this.c = Arrays.copyOf(iArr, i3);
        }
        if (i == 1) {
            long[] jArr = this.d;
            if (jArr.length < i3) {
                this.d = Arrays.copyOf(jArr, i3);
                return;
            }
            return;
        }
        if (i == 2) {
            double[] dArr = this.e;
            if (dArr.length < i3) {
                this.e = Arrays.copyOf(dArr, i3);
                return;
            }
            return;
        }
        if (i == 3) {
            String[] strArr = this.f;
            if (strArr.length < i3) {
                this.f = (String[]) Arrays.copyOf(strArr, i3);
                return;
            }
            return;
        }
        if (i != 4) {
            return;
        }
        byte[][] bArr = this.g;
        if (bArr.length < i3) {
            this.g = (byte[][]) Arrays.copyOf(bArr, i3);
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final void b() {
        this.b.b(new kc(this, new v2((byte) 3), (byte) 0));
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindBlob(int i, byte[] bArr) {
        bArr.getClass();
        a(4, i);
        this.c[i] = 4;
        this.g[i] = bArr;
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindDouble(int i, double d) {
        a(2, i);
        this.c[i] = 2;
        this.e[i] = d;
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindLong(int i, long j) {
        a(1, i);
        this.c[i] = 1;
        this.d[i] = j;
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindNull(int i) {
        a(5, i);
        this.c[i] = 5;
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindString(int i, String str) {
        str.getClass();
        a(3, i);
        this.c[i] = 3;
        this.f[i] = str;
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void clearBindings() {
        this.c = new int[0];
        this.d = new long[0];
        this.e = new double[0];
        this.f = new String[0];
        this.g = new byte[0][];
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        clearBindings();
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final int j() {
        return ((Number) this.b.b(new kc(this, new v2((byte) 1), (byte) 0))).intValue();
    }
}
