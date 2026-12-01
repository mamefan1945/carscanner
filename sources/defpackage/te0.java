package defpackage;

import android.database.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteStatement;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class te0 extends se0 implements SupportSQLiteStatement {
    public final SQLiteStatement c;

    public te0(SQLiteStatement sQLiteStatement) {
        super(sQLiteStatement);
        this.c = sQLiteStatement;
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final long E() {
        return this.c.executeInsert();
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final void b() {
        this.c.execute();
    }

    @Override // androidx.sqlite.db.SupportSQLiteStatement
    public final int j() {
        return this.c.executeUpdateDelete();
    }
}
