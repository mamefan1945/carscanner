package defpackage;

import android.database.sqlite.SQLiteProgram;
import androidx.sqlite.db.SupportSQLiteProgram;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class se0 implements SupportSQLiteProgram {
    public final /* synthetic */ byte a;
    public final Object b;

    public se0() {
        this.a = (byte) 1;
        this.b = new ArrayList();
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindBlob(int i, byte[] bArr) {
        switch (this.a) {
            case 0:
                bArr.getClass();
                ((SQLiteProgram) this.b).bindBlob(i, bArr);
                break;
            default:
                c(i, bArr);
                break;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindDouble(int i, double d) {
        switch (this.a) {
            case 0:
                ((SQLiteProgram) this.b).bindDouble(i, d);
                break;
            default:
                c(i, Double.valueOf(d));
                break;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindLong(int i, long j) {
        switch (this.a) {
            case 0:
                ((SQLiteProgram) this.b).bindLong(i, j);
                break;
            default:
                c(i, Long.valueOf(j));
                break;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindNull(int i) {
        switch (this.a) {
            case 0:
                ((SQLiteProgram) this.b).bindNull(i);
                break;
            default:
                c(i, null);
                break;
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public final void bindString(int i, String str) {
        switch (this.a) {
            case 0:
                str.getClass();
                ((SQLiteProgram) this.b).bindString(i, str);
                break;
            default:
                c(i, str);
                break;
        }
    }

    public void c(int i, Object obj) {
        int size;
        int i2 = i - 1;
        ArrayList arrayList = (ArrayList) this.b;
        if (i2 >= arrayList.size() && (size = arrayList.size()) <= i2) {
            while (true) {
                arrayList.add(null);
                if (size == i2) {
                    break;
                } else {
                    size++;
                }
            }
        }
        arrayList.set(i2, obj);
    }

    @Override // androidx.sqlite.db.SupportSQLiteProgram
    public void clearBindings() {
        ((SQLiteProgram) this.b).clearBindings();
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        switch (this.a) {
            case 0:
                ((SQLiteProgram) this.b).close();
                break;
        }
    }

    public se0(SQLiteProgram sQLiteProgram) {
        this.a = (byte) 0;
        this.b = sQLiteProgram;
    }

    private final void a() {
    }
}
