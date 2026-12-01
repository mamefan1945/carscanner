package androidx.work.impl.model;

import androidx.lifecycle.LiveData;
import androidx.room.RoomDatabase;
import androidx.room.RoomRawQuery;
import androidx.room.RoomSQLiteQuery;
import androidx.room.coroutines.FlowUtil;
import androidx.room.util.DBUtil;
import androidx.room.util.RelationUtil;
import androidx.room.util.SQLiteStatementUtil;
import androidx.room.util.StringUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.work.Data;
import defpackage.eb;
import defpackage.fb;
import defpackage.ib;
import defpackage.xi1;
import defpackage.y40;
import defpackage.yi1;
import java.util.Iterator;
import java.util.List;
import kotlin.reflect.KClass;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RawWorkInfoDao_Impl implements RawWorkInfoDao {
    public static final Companion Companion = new Companion(0);
    public final RoomDatabase a;

    public RawWorkInfoDao_Impl(RoomDatabase roomDatabase) {
        roomDatabase.getClass();
        this.a = roomDatabase;
    }

    public final void a(SQLiteConnection sQLiteConnection, ib ibVar) {
        fb fbVar = (fb) ibVar.keySet();
        ib ibVar2 = fbVar.a;
        if (ibVar2.isEmpty()) {
            return;
        }
        if (ibVar.c > 999) {
            RelationUtil.recursiveFetchArrayMap(ibVar, true, new yi1(this, sQLiteConnection, (byte) 0));
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT `progress`,`work_spec_id` FROM `WorkProgress` WHERE `work_spec_id` IN (");
        StringUtil.appendPlaceholders(sb, ibVar2.c);
        sb.append(")");
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(sb.toString());
        Iterator it = fbVar.iterator();
        int i = 1;
        while (true) {
            eb ebVar = (eb) it;
            if (!ebVar.hasNext()) {
                try {
                    break;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            }
            sQLiteStatementPrepare.mo10bindText(i, (String) ebVar.next());
            i++;
        }
        int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "work_spec_id");
        if (columnIndex == -1) {
            sQLiteStatementPrepare.close();
            return;
        }
        while (sQLiteStatementPrepare.step()) {
            List list = (List) ibVar.get(sQLiteStatementPrepare.getText(columnIndex));
            if (list != null) {
                list.add(Data.Companion.fromByteArray(sQLiteStatementPrepare.getBlob(0)));
            }
        }
        sQLiteStatementPrepare.close();
    }

    public final void b(SQLiteConnection sQLiteConnection, ib ibVar) {
        fb fbVar = (fb) ibVar.keySet();
        ib ibVar2 = fbVar.a;
        if (ibVar2.isEmpty()) {
            return;
        }
        if (ibVar.c > 999) {
            RelationUtil.recursiveFetchArrayMap(ibVar, true, new yi1(this, sQLiteConnection, (byte) 1));
            return;
        }
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT `tag`,`work_spec_id` FROM `WorkTag` WHERE `work_spec_id` IN (");
        StringUtil.appendPlaceholders(sb, ibVar2.c);
        sb.append(")");
        SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare(sb.toString());
        Iterator it = fbVar.iterator();
        int i = 1;
        while (true) {
            eb ebVar = (eb) it;
            if (!ebVar.hasNext()) {
                try {
                    break;
                } catch (Throwable th) {
                    sQLiteStatementPrepare.close();
                    throw th;
                }
            }
            sQLiteStatementPrepare.mo10bindText(i, (String) ebVar.next());
            i++;
        }
        int columnIndex = SQLiteStatementUtil.getColumnIndex(sQLiteStatementPrepare, "work_spec_id");
        if (columnIndex == -1) {
            sQLiteStatementPrepare.close();
            return;
        }
        while (sQLiteStatementPrepare.step()) {
            List list = (List) ibVar.get(sQLiteStatementPrepare.getText(columnIndex));
            if (list != null) {
                list.add(sQLiteStatementPrepare.getText(0));
            }
        }
        sQLiteStatementPrepare.close();
    }

    @Override // androidx.work.impl.model.RawWorkInfoDao
    public List<WorkSpec.WorkInfoPojo> getWorkInfoPojos(SupportSQLiteQuery supportSQLiteQuery) {
        supportSQLiteQuery.getClass();
        RoomRawQuery roomRawQuery = RoomSQLiteQuery.Companion.copyFrom(supportSQLiteQuery).toRoomRawQuery();
        return (List) DBUtil.performBlocking(this.a, true, false, new xi1(roomRawQuery.getSql(), roomRawQuery, this, (byte) 0));
    }

    @Override // androidx.work.impl.model.RawWorkInfoDao
    public Flow<List<WorkSpec.WorkInfoPojo>> getWorkInfoPojosFlow(SupportSQLiteQuery supportSQLiteQuery) {
        supportSQLiteQuery.getClass();
        RoomRawQuery roomRawQuery = RoomSQLiteQuery.Companion.copyFrom(supportSQLiteQuery).toRoomRawQuery();
        xi1 xi1Var = new xi1(roomRawQuery.getSql(), roomRawQuery, this, (byte) 1);
        return FlowUtil.createFlow(this.a, false, new String[]{"WorkTag", "WorkProgress", "WorkSpec"}, xi1Var);
    }

    @Override // androidx.work.impl.model.RawWorkInfoDao
    public LiveData<List<WorkSpec.WorkInfoPojo>> getWorkInfoPojosLiveData(SupportSQLiteQuery supportSQLiteQuery) {
        supportSQLiteQuery.getClass();
        RoomRawQuery roomRawQuery = RoomSQLiteQuery.Companion.copyFrom(supportSQLiteQuery).toRoomRawQuery();
        return this.a.getInvalidationTracker().b(new String[]{"WorkTag", "WorkProgress", "WorkSpec"}, false, new xi1(roomRawQuery.getSql(), roomRawQuery, this, (byte) 2));
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final List<KClass<?>> getRequiredConverters() {
            return y40.INSTANCE;
        }

        private Companion() {
        }
    }
}
