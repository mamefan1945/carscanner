package androidx.room;

import android.database.sqlite.SQLiteConstraintException;
import defpackage.ps0;
import defpackage.ty1;
import defpackage.vo;
import java.util.Collection;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class EntityUpsertionAdapter<T> {
    public final EntityInsertionAdapter a;
    public final EntityDeletionOrUpdateAdapter b;

    public EntityUpsertionAdapter(EntityInsertionAdapter<T> entityInsertionAdapter, EntityDeletionOrUpdateAdapter<T> entityDeletionOrUpdateAdapter) {
        entityInsertionAdapter.getClass();
        entityDeletionOrUpdateAdapter.getClass();
        this.a = entityInsertionAdapter;
        this.b = entityDeletionOrUpdateAdapter;
    }

    public static void a(SQLiteConstraintException sQLiteConstraintException) {
        String message = sQLiteConstraintException.getMessage();
        if (message == null) {
            throw sQLiteConstraintException;
        }
        if (ty1.v(0, 2, message, "unique", true) < 0 && ty1.v(0, 2, message, "2067", false) < 0 && ty1.v(0, 2, message, "1555", false) < 0) {
            throw sQLiteConstraintException;
        }
    }

    public final void upsert(Iterable<? extends T> iterable) {
        iterable.getClass();
        for (T t : iterable) {
            try {
                this.a.insert(t);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(t);
            }
        }
    }

    public final long upsertAndReturnId(T t) {
        try {
            return this.a.insertAndReturnId(t);
        } catch (SQLiteConstraintException e) {
            a(e);
            this.b.handle(t);
            return -1L;
        }
    }

    public final long[] upsertAndReturnIdsArray(Collection<? extends T> collection) {
        long jInsertAndReturnId;
        collection.getClass();
        Iterator<? extends T> it = collection.iterator();
        int size = collection.size();
        long[] jArr = new long[size];
        for (int i = 0; i < size; i++) {
            T next = it.next();
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(next);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(next);
                jInsertAndReturnId = -1;
            }
            jArr[i] = jInsertAndReturnId;
        }
        return jArr;
    }

    public final Long[] upsertAndReturnIdsArrayBox(Collection<? extends T> collection) {
        long jInsertAndReturnId;
        collection.getClass();
        Iterator<? extends T> it = collection.iterator();
        int size = collection.size();
        Long[] lArr = new Long[size];
        for (int i = 0; i < size; i++) {
            T next = it.next();
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(next);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(next);
                jInsertAndReturnId = -1;
            }
            lArr[i] = Long.valueOf(jInsertAndReturnId);
        }
        return lArr;
    }

    public final List<Long> upsertAndReturnIdsList(Collection<? extends T> collection) {
        collection.getClass();
        ps0 ps0VarF = vo.f();
        for (T t : collection) {
            try {
                ps0VarF.add(Long.valueOf(this.a.insertAndReturnId(t)));
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(t);
                ps0VarF.add(-1L);
            }
        }
        return vo.b(ps0VarF);
    }

    public final void upsert(T[] tArr) {
        tArr.getClass();
        for (T t : tArr) {
            try {
                this.a.insert(t);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(t);
            }
        }
    }

    public final void upsert(T t) {
        try {
            this.a.insert(t);
        } catch (SQLiteConstraintException e) {
            a(e);
            this.b.handle(t);
        }
    }

    public final long[] upsertAndReturnIdsArray(T[] tArr) {
        long jInsertAndReturnId;
        tArr.getClass();
        int length = tArr.length;
        long[] jArr = new long[length];
        for (int i = 0; i < length; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(tArr[i]);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(tArr[i]);
                jInsertAndReturnId = -1;
            }
            jArr[i] = jInsertAndReturnId;
        }
        return jArr;
    }

    public final Long[] upsertAndReturnIdsArrayBox(T[] tArr) {
        long jInsertAndReturnId;
        tArr.getClass();
        int length = tArr.length;
        Long[] lArr = new Long[length];
        for (int i = 0; i < length; i++) {
            try {
                jInsertAndReturnId = this.a.insertAndReturnId(tArr[i]);
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(tArr[i]);
                jInsertAndReturnId = -1;
            }
            lArr[i] = Long.valueOf(jInsertAndReturnId);
        }
        return lArr;
    }

    public final List<Long> upsertAndReturnIdsList(T[] tArr) {
        tArr.getClass();
        ps0 ps0VarF = vo.f();
        for (T t : tArr) {
            try {
                ps0VarF.add(Long.valueOf(this.a.insertAndReturnId(t)));
            } catch (SQLiteConstraintException e) {
                a(e);
                this.b.handle(t);
                ps0VarF.add(-1L);
            }
        }
        return vo.b(ps0VarF);
    }
}
