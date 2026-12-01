package defpackage;

import androidx.room.InvalidationTracker;
import androidx.room.RoomDatabase;
import androidx.room.k;
import androidx.room.m;
import androidx.room.r;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class sm0 extends of0 implements Function0 {
    public final /* synthetic */ byte g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ sm0(int i, Object obj, Class cls, String str, String str2, int i2, byte b) {
        super(i, obj, cls, str, str2, i2);
        this.g = b;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws Exception {
        switch (this.g) {
            case 0:
                InvalidationTracker invalidationTracker = (InvalidationTracker) this.receiver;
                InvalidationTracker.Companion companion = InvalidationTracker.Companion;
                synchronized (invalidationTracker.l) {
                    try {
                        m mVar = invalidationTracker.k;
                        if (mVar != null) {
                            ReentrantLock reentrantLock = invalidationTracker.e;
                            reentrantLock.lock();
                            try {
                                List listX = uo.X(invalidationTracker.d.keySet());
                                reentrantLock.unlock();
                                ArrayList arrayList = new ArrayList();
                                for (Object obj : listX) {
                                    InvalidationTracker.Observer observer = (InvalidationTracker.Observer) obj;
                                    observer.getClass();
                                    if (!(observer instanceof k)) {
                                        arrayList.add(obj);
                                    }
                                }
                                if (arrayList.isEmpty()) {
                                    mVar.a();
                                }
                            } catch (Throwable th) {
                                reentrantLock.unlock();
                                throw th;
                            }
                        }
                        o81 o81Var = invalidationTracker.c.h;
                        ReentrantLock reentrantLock2 = o81Var.a;
                        reentrantLock2.lock();
                        try {
                            boolean[] zArr = o81Var.c;
                            Arrays.fill(zArr, 0, zArr.length, false);
                            o81Var.d = true;
                            reentrantLock2.unlock();
                        } catch (Throwable th2) {
                            reentrantLock2.unlock();
                            throw th2;
                        }
                    } catch (Throwable th3) {
                        throw th3;
                    }
                }
                return w82.INSTANCE;
            default:
                RoomDatabase roomDatabase = (RoomDatabase) this.receiver;
                RoomDatabase.Companion companion2 = RoomDatabase.Companion;
                qs qsVar = roomDatabase.b;
                if (qsVar == null) {
                    im0.v("coroutineScope");
                    throw null;
                }
                fn0 fn0Var = (fn0) qsVar.b.get(fn0.Key);
                if (fn0Var == null) {
                    cs.j(qsVar, "Scope cannot be cancelled because it does not have a job: ");
                    return null;
                }
                fn0Var.c(null);
                m mVar2 = roomDatabase.getInvalidationTracker().k;
                if (mVar2 != null) {
                    mVar2.a();
                }
                r rVar = roomDatabase.f;
                if (rVar == null) {
                    im0.v("connectionManager");
                    throw null;
                }
                rVar.f.close();
                SupportSQLiteOpenHelper supportSQLiteOpenHelper = rVar.g;
                if (supportSQLiteOpenHelper != null) {
                    supportSQLiteOpenHelper.close();
                }
                return w82.INSTANCE;
        }
    }
}
