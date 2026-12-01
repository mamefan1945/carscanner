package defpackage;

import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteDatabase;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class zz1 implements SQLiteStatement {
    public static final uz1 Companion = new uz1();
    public final SupportSQLiteDatabase a;
    public final String b;
    public boolean c;

    public zz1(SupportSQLiteDatabase supportSQLiteDatabase, String str) {
        this.a = supportSQLiteDatabase;
        this.b = str;
    }

    public final void a() {
        if (this.c) {
            throw b2.h(21, "statement is closed");
        }
    }

    @Override // androidx.sqlite.SQLiteStatement
    /* JADX INFO: renamed from: clearBindings */
    public void mo11clearBindings() {
        a();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public void reset() {
        a();
    }

    @Override // androidx.sqlite.SQLiteStatement
    public boolean s() {
        return getLong(0) != 0;
    }
}
