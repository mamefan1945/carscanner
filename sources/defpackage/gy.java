package defpackage;

import androidx.room.EntityInsertAdapter;
import androidx.sqlite.SQLiteStatement;
import androidx.work.impl.model.Dependency;
import androidx.work.impl.model.Preference;
import androidx.work.impl.model.SystemIdInfo;
import androidx.work.impl.model.WorkName;
import androidx.work.impl.model.WorkTag;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gy extends EntityInsertAdapter {
    public final /* synthetic */ byte a;

    @Override // androidx.room.EntityInsertAdapter
    public final void bind(SQLiteStatement sQLiteStatement, Object obj) {
        switch (this.a) {
            case 0:
                Dependency dependency = (Dependency) obj;
                sQLiteStatement.getClass();
                dependency.getClass();
                sQLiteStatement.mo10bindText(1, dependency.getWorkSpecId());
                sQLiteStatement.mo10bindText(2, dependency.getPrerequisiteId());
                break;
            case 1:
                Preference preference = (Preference) obj;
                sQLiteStatement.getClass();
                preference.getClass();
                sQLiteStatement.mo10bindText(1, preference.getKey());
                Long value = preference.getValue();
                if (value != null) {
                    sQLiteStatement.mo8bindLong(2, value.longValue());
                } else {
                    sQLiteStatement.mo9bindNull(2);
                }
                break;
            case 2:
                SystemIdInfo systemIdInfo = (SystemIdInfo) obj;
                sQLiteStatement.getClass();
                systemIdInfo.getClass();
                sQLiteStatement.mo10bindText(1, systemIdInfo.workSpecId);
                sQLiteStatement.mo8bindLong(2, systemIdInfo.getGeneration());
                sQLiteStatement.mo8bindLong(3, systemIdInfo.systemId);
                break;
            case 3:
                WorkName workName = (WorkName) obj;
                sQLiteStatement.getClass();
                workName.getClass();
                sQLiteStatement.mo10bindText(1, workName.getName());
                sQLiteStatement.mo10bindText(2, workName.getWorkSpecId());
                break;
            default:
                WorkTag workTag = (WorkTag) obj;
                sQLiteStatement.getClass();
                workTag.getClass();
                sQLiteStatement.mo10bindText(1, workTag.getTag());
                sQLiteStatement.mo10bindText(2, workTag.getWorkSpecId());
                break;
        }
    }

    @Override // androidx.room.EntityInsertAdapter
    public final String createQuery() {
        switch (this.a) {
            case 0:
                return "INSERT OR IGNORE INTO `Dependency` (`work_spec_id`,`prerequisite_id`) VALUES (?,?)";
            case 1:
                return "INSERT OR REPLACE INTO `Preference` (`key`,`long_value`) VALUES (?,?)";
            case 2:
                return "INSERT OR REPLACE INTO `SystemIdInfo` (`work_spec_id`,`generation`,`system_id`) VALUES (?,?,?)";
            case 3:
                return "INSERT OR IGNORE INTO `WorkName` (`name`,`work_spec_id`) VALUES (?,?)";
            default:
                return "INSERT OR IGNORE INTO `WorkTag` (`tag`,`work_spec_id`) VALUES (?,?)";
        }
    }
}
