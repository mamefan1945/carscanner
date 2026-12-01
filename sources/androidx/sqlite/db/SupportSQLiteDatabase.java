package androidx.sqlite.db;

import android.content.ContentValues;
import android.database.Cursor;
import android.os.CancellationSignal;
import java.io.Closeable;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface SupportSQLiteDatabase extends Closeable {
    void A();

    Cursor B(SupportSQLiteQuery supportSQLiteQuery);

    boolean C();

    int D(ContentValues contentValues, Object[] objArr);

    void d();

    List e();

    void f(int i);

    void g();

    String getPath();

    void h(String str);

    boolean inTransaction();

    boolean isOpen();

    SupportSQLiteStatement k(String str);

    void n();

    Cursor o(SupportSQLiteQuery supportSQLiteQuery, CancellationSignal cancellationSignal);

    boolean r();

    void t(Object[] objArr);

    void u();

    void v();

    Cursor z(String str);
}
