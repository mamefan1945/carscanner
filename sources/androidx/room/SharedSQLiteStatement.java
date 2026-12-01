package androidx.room;

import androidx.sqlite.db.SupportSQLiteStatement;
import defpackage.j02;
import defpackage.ob;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class SharedSQLiteStatement {
    public final RoomDatabase a;
    public final AtomicBoolean b;
    public final j02 c;

    public SharedSQLiteStatement(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
        this.b = new AtomicBoolean(false);
        this.c = new j02(new ob(this, (byte) 20));
    }

    public SupportSQLiteStatement acquire() {
        assertNotMainThread();
        if (this.b.compareAndSet(false, true)) {
            return (SupportSQLiteStatement) this.c.getValue();
        }
        return this.a.compileStatement(createQuery());
    }

    public void assertNotMainThread() {
        this.a.assertNotMainThread();
    }

    public abstract String createQuery();

    public void release(SupportSQLiteStatement supportSQLiteStatement) {
        supportSQLiteStatement.getClass();
        if (supportSQLiteStatement == ((SupportSQLiteStatement) this.c.getValue())) {
            this.b.set(false);
        }
    }
}
