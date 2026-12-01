package androidx.room;

import android.database.SQLException;
import androidx.sqlite.SQLiteConnection;
import defpackage.ps0;
import defpackage.ty1;
import defpackage.uo;
import defpackage.vo;
import defpackage.y40;
import java.util.Collection;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EntityUpsertAdapter<T> {
    public static final Companion Companion = new Companion(0);
    public final EntityInsertAdapter a;
    public final EntityDeleteOrUpdateAdapter b;

    public EntityUpsertAdapter(EntityInsertAdapter<T> entityInsertAdapter, EntityDeleteOrUpdateAdapter<T> entityDeleteOrUpdateAdapter) {
        entityInsertAdapter.getClass();
        entityDeleteOrUpdateAdapter.getClass();
        this.a = entityInsertAdapter;
        this.b = entityDeleteOrUpdateAdapter;
    }

    public static void a(SQLException sQLException) {
        String message = sQLException.getMessage();
        if (message == null) {
            throw sQLException;
        }
        if (ty1.v(0, 2, message, "unique", true) < 0 && ty1.v(0, 2, message, "2067", false) < 0 && ty1.v(0, 2, message, "1555", false) < 0) {
            throw sQLException;
        }
    }

    public final void upsert(SQLiteConnection sQLiteConnection, Iterable<? extends T> iterable) throws Exception {
        sQLiteConnection.getClass();
        if (iterable == null) {
            return;
        }
        for (T t : iterable) {
            try {
                this.a.insert(sQLiteConnection, t);
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, t);
            }
        }
    }

    public final long upsertAndReturnId(SQLiteConnection sQLiteConnection, T t) throws Exception {
        sQLiteConnection.getClass();
        try {
            return this.a.insertAndReturnId(sQLiteConnection, t);
        } catch (SQLException e) {
            a(e);
            this.b.handle(sQLiteConnection, t);
            return -1L;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final long[] upsertAndReturnIdsArray(SQLiteConnection sQLiteConnection, Collection<? extends T> collection) throws Exception {
        long jInsertAndReturnId;
        sQLiteConnection.getClass();
        if (collection == null) {
            return new long[0];
        }
        int size = collection.size();
        long[] jArr = new long[size];
        for (int i = 0; i < size; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(sQLiteConnection, uo.F(i, collection));
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, uo.F(i, collection));
                jInsertAndReturnId = -1;
            }
            jArr[i] = jInsertAndReturnId;
        }
        return jArr;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final Long[] upsertAndReturnIdsArrayBox(SQLiteConnection sQLiteConnection, Collection<? extends T> collection) throws Exception {
        long jInsertAndReturnId;
        sQLiteConnection.getClass();
        if (collection == null) {
            return new Long[0];
        }
        int size = collection.size();
        Long[] lArr = new Long[size];
        for (int i = 0; i < size; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(sQLiteConnection, uo.F(i, collection));
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, uo.F(i, collection));
                jInsertAndReturnId = -1;
            }
            lArr[i] = Long.valueOf(jInsertAndReturnId);
        }
        return lArr;
    }

    public final List<Long> upsertAndReturnIdsList(SQLiteConnection sQLiteConnection, Collection<? extends T> collection) throws Exception {
        sQLiteConnection.getClass();
        if (collection == null) {
            return y40.INSTANCE;
        }
        ps0 ps0VarF = vo.f();
        for (T t : collection) {
            try {
                ps0VarF.add(Long.valueOf(this.a.insertAndReturnId(sQLiteConnection, t)));
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, t);
                ps0VarF.add(-1L);
            }
        }
        return vo.b(ps0VarF);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    public final void upsert(SQLiteConnection sQLiteConnection, T[] tArr) throws Exception {
        sQLiteConnection.getClass();
        if (tArr == null) {
            return;
        }
        for (T t : tArr) {
            try {
                this.a.insert(sQLiteConnection, t);
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, t);
            }
        }
    }

    public final void upsert(SQLiteConnection sQLiteConnection, T t) throws Exception {
        sQLiteConnection.getClass();
        try {
            this.a.insert(sQLiteConnection, t);
        } catch (SQLException e) {
            a(e);
            this.b.handle(sQLiteConnection, t);
        }
    }

    public final long[] upsertAndReturnIdsArray(SQLiteConnection sQLiteConnection, T[] tArr) throws Exception {
        long jInsertAndReturnId;
        sQLiteConnection.getClass();
        if (tArr == null) {
            return new long[0];
        }
        int length = tArr.length;
        long[] jArr = new long[length];
        for (int i = 0; i < length; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(sQLiteConnection, tArr[i]);
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, tArr[i]);
                jInsertAndReturnId = -1;
            }
            jArr[i] = jInsertAndReturnId;
        }
        return jArr;
    }

    public final Long[] upsertAndReturnIdsArrayBox(SQLiteConnection sQLiteConnection, T[] tArr) throws Exception {
        long jInsertAndReturnId;
        sQLiteConnection.getClass();
        if (tArr == null) {
            return new Long[0];
        }
        int length = tArr.length;
        Long[] lArr = new Long[length];
        for (int i = 0; i < length; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(sQLiteConnection, tArr[i]);
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, tArr[i]);
                jInsertAndReturnId = -1;
            }
            lArr[i] = Long.valueOf(jInsertAndReturnId);
        }
        return lArr;
    }

    public final List<Long> upsertAndReturnIdsList(SQLiteConnection sQLiteConnection, T[] tArr) throws Exception {
        sQLiteConnection.getClass();
        if (tArr == null) {
            return y40.INSTANCE;
        }
        ps0 ps0VarF = vo.f();
        for (T t : tArr) {
            try {
                ps0VarF.add(Long.valueOf(this.a.insertAndReturnId(sQLiteConnection, t)));
            } catch (SQLException e) {
                a(e);
                this.b.handle(sQLiteConnection, t);
                ps0VarF.add(-1L);
            }
        }
        return vo.b(ps0VarF);
    }
}
