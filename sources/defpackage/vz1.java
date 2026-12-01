package defpackage;

import androidx.sqlite.SQLite;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteStatement;
import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vz1 extends zz1 {
    public final /* synthetic */ byte d;
    public final Object e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public vz1(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        super(supportSQLiteDatabase, str);
        this.d = (byte) 1;
        this.e = supportSQLiteDatabase.k(str);
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindBlob */
    public final void mo6bindBlob(int i, byte[] bArr) {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                bArr.getClass();
                ((xz1) obj).mo6bindBlob(i, bArr);
                return;
            case 1:
                bArr.getClass();
                a();
                ((SupportSQLiteStatement) obj).bindBlob(i, bArr);
                return;
            default:
                bArr.getClass();
                a();
                SQLite.throwSQLiteException(25, "column index out of range");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindDouble */
    public final void mo7bindDouble(int i, double d) {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((xz1) obj).mo7bindDouble(i, d);
                return;
            case 1:
                a();
                ((SupportSQLiteStatement) obj).bindDouble(i, d);
                return;
            default:
                a();
                SQLite.throwSQLiteException(25, "column index out of range");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindLong */
    public final void mo8bindLong(int i, long j) {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((xz1) obj).mo8bindLong(i, j);
                return;
            case 1:
                a();
                ((SupportSQLiteStatement) obj).bindLong(i, j);
                return;
            default:
                a();
                SQLite.throwSQLiteException(25, "column index out of range");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindNull */
    public final void mo9bindNull(int i) {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((xz1) obj).mo9bindNull(i);
                return;
            case 1:
                a();
                ((SupportSQLiteStatement) obj).bindNull(i);
                return;
            default:
                a();
                SQLite.throwSQLiteException(25, "column index out of range");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: bindText */
    public final void mo10bindText(int i, String str) {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                str.getClass();
                ((xz1) obj).mo10bindText(i, str);
                return;
            case 1:
                str.getClass();
                a();
                ((SupportSQLiteStatement) obj).bindString(i, str);
                return;
            default:
                str.getClass();
                a();
                SQLite.throwSQLiteException(25, "column index out of range");
                throw new tp();
        }
    }

    @Override // defpackage.zz1, androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: clearBindings */
    public void mo11clearBindings() {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((xz1) obj).mo11clearBindings();
                break;
            case 1:
                a();
                ((SupportSQLiteStatement) obj).clearBindings();
                break;
            default:
                super.mo11clearBindings();
                break;
        }
    }

    @Override // java.lang.AutoCloseable
    public final void close() throws IOException {
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((xz1) obj).close();
                break;
            case 1:
                ((SupportSQLiteStatement) obj).close();
                this.c = true;
                break;
            default:
                this.c = true;
                break;
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final byte[] getBlob(int i) {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).getBlob(i);
            case 1:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
            default:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final int getColumnCount() {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).getColumnCount();
            case 1:
                a();
                return 0;
            default:
                a();
                return 0;
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getColumnName(int i) {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).getColumnName(i);
            case 1:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
            default:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final long getLong(int i) {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).getLong(i);
            case 1:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
            default:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final String getText(int i) {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).getText(i);
            case 1:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
            default:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean isNull(int i) {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).isNull(i);
            case 1:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
            default:
                a();
                SQLite.throwSQLiteException(21, "no row");
                throw new tp();
        }
    }

    @Override // defpackage.zz1, androidx.sqlite.SQLiteStatement
    public void reset() {
        switch (this.d) {
            case 0:
                ((xz1) this.e).reset();
                break;
            default:
                super.reset();
                break;
        }
    }

    @Override // defpackage.zz1, androidx.sqlite.SQLiteStatement
    public boolean s() {
        switch (this.d) {
            case 0:
                return ((xz1) this.e).s();
            default:
                return super.s();
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    public final boolean step() {
        byte b = this.d;
        SupportSQLiteDatabase supportSQLiteDatabase = this.a;
        Object obj = this.e;
        switch (b) {
            case 0:
                xz1 xz1Var = (xz1) obj;
                boolean zStep = xz1Var.step();
                if (xz1Var.getText(0).equalsIgnoreCase("wal")) {
                    supportSQLiteDatabase.r();
                } else {
                    supportSQLiteDatabase.g();
                }
                return zStep;
            case 1:
                a();
                ((SupportSQLiteStatement) obj).b();
                return false;
            default:
                int i = yz1.$EnumSwitchMapping$0[((tz1) obj).ordinal()];
                if (i == 1) {
                    supportSQLiteDatabase.u();
                    supportSQLiteDatabase.A();
                } else if (i == 2) {
                    supportSQLiteDatabase.A();
                } else if (i == 3) {
                    supportSQLiteDatabase.d();
                } else if (i == 4) {
                    supportSQLiteDatabase.v();
                } else {
                    if (i != 5) {
                        throw new tp();
                    }
                    supportSQLiteDatabase.n();
                }
                return false;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ vz1(SupportSQLiteDatabase supportSQLiteDatabase, String str, Object obj, byte b) {
        super(supportSQLiteDatabase, str);
        this.d = b;
        this.e = obj;
    }
}
