package androidx.work.impl.model;

import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.work.WorkInfo;
import defpackage.at;
import java.util.List;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RawWorkInfoDaoKt {
    public static final Flow<List<WorkInfo>> getWorkInfoPojosFlow(RawWorkInfoDao rawWorkInfoDao, at atVar, SupportSQLiteQuery supportSQLiteQuery) {
        rawWorkInfoDao.getClass();
        atVar.getClass();
        supportSQLiteQuery.getClass();
        return WorkSpecDaoKt.a(rawWorkInfoDao.getWorkInfoPojosFlow(supportSQLiteQuery), atVar);
    }
}
